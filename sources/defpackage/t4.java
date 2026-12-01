package defpackage;

import com.google.crypto.tink.aead.internal.AesGcmSiv;
import com.google.crypto.tink.aead.internal.ChaCha20Poly1305Jce;
import com.google.crypto.tink.internal.ConscryptUtil;
import com.google.crypto.tink.subtle.EngineFactory;
import java.security.GeneralSecurityException;
import java.security.Provider;
import java.security.SecureRandom;
import java.util.Random;
import javax.crypto.Cipher;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t4 extends ThreadLocal {
    public final /* synthetic */ byte a;

    public /* synthetic */ t4(byte b) {
        this.a = b;
    }

    /* JADX WARN: Code duplicated, block: B:16:0x002c  */
    /* JADX WARN: Code duplicated, block: B:72:0x0027 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    @Override // java.lang.ThreadLocal
    public final Object initialValue() {
        SecureRandom secureRandom;
        Provider providerProviderWithReflectionOrNull;
        switch (this.a) {
            case 0:
                try {
                    return EngineFactory.CIPHER.getInstance("AES/CTR/NoPadding");
                } catch (GeneralSecurityException e) {
                    throw new IllegalStateException(e);
                }
            case 1:
                try {
                    return EngineFactory.CIPHER.getInstance("AES/CTR/NOPADDING");
                } catch (GeneralSecurityException e2) {
                    throw new IllegalStateException(e2);
                }
            case 2:
                try {
                    return EngineFactory.CIPHER.getInstance("AES/GCM/NoPadding");
                } catch (GeneralSecurityException e3) {
                    throw new IllegalStateException(e3);
                }
            case 3:
                try {
                    Cipher engineFactory = EngineFactory.CIPHER.getInstance("AES/GCM-SIV/NoPadding");
                    if (AesGcmSiv.isAesGcmSivCipher(engineFactory)) {
                        return engineFactory;
                    }
                    return null;
                } catch (GeneralSecurityException e4) {
                    throw new IllegalStateException(e4);
                }
            case 4:
                try {
                    return EngineFactory.CIPHER.getInstance("AES/CTR/NoPadding");
                } catch (GeneralSecurityException e5) {
                    throw new IllegalStateException(e5);
                }
            case 5:
                try {
                    Cipher engineFactory2 = EngineFactory.CIPHER.getInstance("ChaCha20-Poly1305");
                    if (ChaCha20Poly1305Jce.b(engineFactory2)) {
                        return engineFactory2;
                    }
                    return null;
                } catch (GeneralSecurityException unused) {
                    return null;
                }
            case 6:
                return new Random();
            case 7:
                try {
                    return EngineFactory.CIPHER.getInstance("AES/ECB/NoPadding");
                } catch (GeneralSecurityException e6) {
                    throw new IllegalStateException(e6);
                }
            case 8:
                t4 t4Var = com.google.crypto.tink.internal.Random.a;
                Provider providerProviderOrNull = ConscryptUtil.providerOrNull();
                if (providerProviderOrNull == null) {
                    providerProviderWithReflectionOrNull = ConscryptUtil.providerWithReflectionOrNull();
                    if (providerProviderWithReflectionOrNull != null) {
                        secureRandom = SecureRandom.getInstance("SHA1PRNG", providerProviderWithReflectionOrNull);
                    } else {
                        secureRandom = new SecureRandom();
                    }
                    break;
                } else {
                    try {
                        secureRandom = SecureRandom.getInstance("SHA1PRNG", providerProviderOrNull);
                    } catch (GeneralSecurityException unused2) {
                        providerProviderWithReflectionOrNull = ConscryptUtil.providerWithReflectionOrNull();
                        if (providerProviderWithReflectionOrNull != null) {
                            try {
                                secureRandom = SecureRandom.getInstance("SHA1PRNG", providerProviderWithReflectionOrNull);
                            } catch (GeneralSecurityException unused3) {
                                secureRandom = new SecureRandom();
                            }
                        } else {
                            secureRandom = new SecureRandom();
                        }
                    }
                    break;
                }
                secureRandom.nextLong();
                return secureRandom;
            case 9:
                return Boolean.FALSE;
            default:
                return 0L;
        }
    }
}
