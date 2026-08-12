import FingerprintJS from '@fingerprintjs/fingerprintjs'

let fpPromise

export function getFingerprint() {
  if (!fpPromise) {
    fpPromise = FingerprintJS.load()
  }

  return fpPromise.then(fp => fp.get())
}

export async function getVisitorId() {
  const result = await getFingerprint()
  return result.visitorId
}