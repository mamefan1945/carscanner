package com.google.crypto.tink.integration.android;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.KmsClient;
import com.google.crypto.tink.subtle.Random;
import com.google.crypto.tink.subtle.Validators;
import defpackage.jj1;
import java.io.IOException;
import java.security.GeneralSecurityException;
import java.security.KeyStoreException;
import java.util.Arrays;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AndroidKeystoreKmsClient implements KmsClient {
    public static final String PREFIX = "android-keystore://";
    public static final Object b = new Object();
    public final String a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public String a = null;

        public AndroidKeystoreKmsClient build() {
            return new AndroidKeystoreKmsClient(this);
        }

        public Builder setKeyUri(String str) {
            if (str == null || !str.toLowerCase(Locale.US).startsWith(AndroidKeystoreKmsClient.PREFIX)) {
                jj1.h("val must start with android-keystore://");
                return null;
            }
            this.a = str;
            return this;
        }
    }

    @Deprecated
    public AndroidKeystoreKmsClient(String str) {
        this(new Builder().setKeyUri(str));
    }

    public static boolean a(String str) {
        synchronized (b) {
            try {
                String strValidateKmsKeyUriAndRemovePrefix = Validators.validateKmsKeyUriAndRemovePrefix(PREFIX, str);
                if (AndroidKeystore.hasKey(strValidateKmsKeyUriAndRemovePrefix)) {
                    return false;
                }
                AndroidKeystore.generateNewAes256GcmKey(strValidateKmsKeyUriAndRemovePrefix);
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public static void generateNewAeadKey(String str) {
        synchronized (b) {
            try {
                String strValidateKmsKeyUriAndRemovePrefix = Validators.validateKmsKeyUriAndRemovePrefix(PREFIX, str);
                if (AndroidKeystore.hasKey(strValidateKmsKeyUriAndRemovePrefix)) {
                    throw new IllegalArgumentException("cannot generate a new key " + str + " because it already exists; please delete it with deleteKey() and try again");
                }
                AndroidKeystore.generateNewAes256GcmKey(strValidateKmsKeyUriAndRemovePrefix);
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public static Aead getOrGenerateNewAeadKey(String str) {
        AndroidKeystoreAesGcm androidKeystoreAesGcm;
        String strValidateKmsKeyUriAndRemovePrefix = Validators.validateKmsKeyUriAndRemovePrefix(PREFIX, str);
        synchronized (b) {
            try {
                if (!AndroidKeystore.hasKey(strValidateKmsKeyUriAndRemovePrefix)) {
                    AndroidKeystore.generateNewAes256GcmKey(strValidateKmsKeyUriAndRemovePrefix);
                }
                androidKeystoreAesGcm = new AndroidKeystoreAesGcm(strValidateKmsKeyUriAndRemovePrefix);
                byte[] bArrRandBytes = Random.randBytes(10);
                byte[] bArr = new byte[0];
                if (!Arrays.equals(bArrRandBytes, androidKeystoreAesGcm.decrypt(androidKeystoreAesGcm.encrypt(bArrRandBytes, bArr), bArr))) {
                    throw new KeyStoreException("cannot use Android Keystore: encryption/decryption of non-empty message and empty aad returns an incorrect result");
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return androidKeystoreAesGcm;
    }

    public void deleteKey(String str) {
        String strValidateKmsKeyUriAndRemovePrefix = Validators.validateKmsKeyUriAndRemovePrefix(PREFIX, str);
        synchronized (b) {
            AndroidKeystore.deleteKey(strValidateKmsKeyUriAndRemovePrefix);
        }
    }

    @Override // com.google.crypto.tink.KmsClient
    public boolean doesSupport(String str) {
        String str2 = this.a;
        if (str2 == null || !str2.equals(str)) {
            return str2 == null && str.toLowerCase(Locale.US).startsWith(PREFIX);
        }
        return true;
    }

    @Override // com.google.crypto.tink.KmsClient
    public Aead getAead(String str) throws GeneralSecurityException {
        AndroidKeystoreAesGcm androidKeystoreAesGcm;
        String str2 = this.a;
        if (str2 != null && !str2.equals(str)) {
            throw new GeneralSecurityException("this client is bound to " + this.a + ", cannot load keys bound to " + str);
        }
        try {
            synchronized (b) {
                try {
                    androidKeystoreAesGcm = new AndroidKeystoreAesGcm(Validators.validateKmsKeyUriAndRemovePrefix(PREFIX, str));
                    byte[] bArrRandBytes = Random.randBytes(10);
                    byte[] bArr = new byte[0];
                    if (!Arrays.equals(bArrRandBytes, androidKeystoreAesGcm.decrypt(androidKeystoreAesGcm.encrypt(bArrRandBytes, bArr), bArr))) {
                        throw new KeyStoreException("cannot use Android Keystore: encryption/decryption of non-empty message and empty aad returns an incorrect result");
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
            return androidKeystoreAesGcm;
        } catch (IOException e) {
            throw new GeneralSecurityException(e);
        }
    }

    public KmsClient withCredentials(String str) {
        return new AndroidKeystoreKmsClient();
    }

    public KmsClient withDefaultCredentials() {
        return new AndroidKeystoreKmsClient();
    }

    public AndroidKeystoreKmsClient() {
        this(new Builder());
    }

    private AndroidKeystoreKmsClient(Builder builder) {
        this.a = builder.a;
    }
}
