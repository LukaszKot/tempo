import {
  InteractionRequiredAuthError,
  type AccountInfo,
} from '@azure/msal-browser'
import { useMsal } from '@azure/msal-react'
import { useEffect, useMemo, useState, type ReactNode } from 'react'
import { authConfig } from '../config'
import { createApi, SignInRequiredError } from './api'
import { startSync } from './startSync'
import { SyncContext } from './syncContext'
import { SyncStore } from './syncStore'

type Props = {
  account: AccountInfo
  onSignInRequired: () => void
  children: ReactNode
}

export default function SyncProvider({
  account,
  onSignInRequired,
  children,
}: Props) {
  const { instance } = useMsal()
  const { homeAccountId } = account
  const [store, setStore] = useState<SyncStore | null>(null)

  const api = useMemo(
    () =>
      createApi(async () => {
        try {
          const { accessToken } = await instance.acquireTokenSilent({
            scopes: [authConfig().apiScope],
            account: instance.getAccount({ homeAccountId }) ?? undefined,
          })
          return accessToken
        } catch (error) {
          if (error instanceof InteractionRequiredAuthError) {
            throw new SignInRequiredError(error.message)
          }
          throw error
        }
      }),
    [instance, homeAccountId],
  )

  useEffect(() => {
    let stop: (() => void) | undefined
    let cancelled = false
    void SyncStore.open(homeAccountId, api).then((opened) => {
      if (cancelled) {
        opened.close()
        return
      }
      const stopSync = startSync(opened, onSignInRequired)
      stop = () => {
        stopSync()
        opened.close()
      }
      setStore(opened)
    })
    return () => {
      cancelled = true
      stop?.()
    }
  }, [api, homeAccountId, onSignInRequired])

  const value = useMemo(() => store && { api, store }, [api, store])

  return value && <SyncContext value={value}>{children}</SyncContext>
}
