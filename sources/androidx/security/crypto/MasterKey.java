package androidx.security.crypto;

import android.content.Context;
import android.os.Build;
import android.security.keystore.KeyGenParameterSpec;
import defpackage.cs;
import defpackage.dx0;
import defpackage.jj1;
import defpackage.kq0;
import defpackage.l2;
import defpackage.v20;
import java.io.IOException;
import java.security.KeyStore;
import java.security.KeyStoreException;
import java.security.NoSuchAlgorithmException;
import java.security.cert.CertificateException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class MasterKey {

    @Deprecated
    public static final int DEFAULT_AES_GCM_MASTER_KEY_SIZE = 256;

    @Deprecated
    public static final String DEFAULT_MASTER_KEY_ALIAS = "_androidx_security_master_key_";
    public final String a;
    public final KeyGenParameterSpec b;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class KeyScheme {
        public static final KeyScheme AES256_GCM;
        public static final /* synthetic */ KeyScheme[] a;

        static {
            KeyScheme keyScheme = new KeyScheme("AES256_GCM", 0);
            AES256_GCM = keyScheme;
            a = new KeyScheme[]{keyScheme};
        }

        public static KeyScheme valueOf(String str) {
            return (KeyScheme) Enum.valueOf(KeyScheme.class, str);
        }

        public static KeyScheme[] values() {
            return (KeyScheme[]) a.clone();
        }
    }

    public MasterKey(Object obj, String str) {
        this.a = str;
        this.b = (KeyGenParameterSpec) obj;
    }

    public static int getDefaultAuthenticationValidityDurationSeconds() {
        return dx0.DEFAULT_FADE_ANIM_DURATION;
    }

    public int getUserAuthenticationValidityDurationSeconds() {
        KeyGenParameterSpec keyGenParameterSpec = this.b;
        if (keyGenParameterSpec == null) {
            return 0;
        }
        return keyGenParameterSpec.getUserAuthenticationValidityDurationSeconds();
    }

    public boolean isKeyStoreBacked() {
        try {
            KeyStore keyStore = KeyStore.getInstance("AndroidKeyStore");
            keyStore.load(null);
            return keyStore.containsAlias(this.a);
        } catch (IOException | KeyStoreException | NoSuchAlgorithmException | CertificateException unused) {
            return false;
        }
    }

    public boolean isStrongBoxBacked() {
        KeyGenParameterSpec keyGenParameterSpec;
        if (Build.VERSION.SDK_INT < 28 || (keyGenParameterSpec = this.b) == null) {
            return false;
        }
        return l2.B(keyGenParameterSpec);
    }

    public boolean isUserAuthenticationRequired() {
        KeyGenParameterSpec keyGenParameterSpec = this.b;
        return keyGenParameterSpec != null && keyGenParameterSpec.isUserAuthenticationRequired();
    }

    public final String toString() {
        return "MasterKey{keyAlias=" + this.a + ", isKeyStoreBacked=" + isKeyStoreBacked() + "}";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class Builder {
        public final String a;
        public KeyGenParameterSpec b;
        public KeyScheme c;
        public boolean d;
        public int e;
        public boolean f;
        public final Context g;

        public Builder(Context context, String str) {
            this.g = context.getApplicationContext();
            this.a = str;
        }

        public MasterKey build() {
            KeyScheme keyScheme = this.c;
            if (keyScheme == null && this.b == null) {
                jj1.h("build() called before setKeyGenParameterSpec or setKeyScheme.");
                return null;
            }
            if (keyScheme == KeyScheme.AES256_GCM) {
                KeyGenParameterSpec.Builder keySize = new KeyGenParameterSpec.Builder(this.a, 3).setBlockModes("GCM").setEncryptionPaddings("NoPadding").setKeySize(256);
                if (this.d) {
                    keySize.setUserAuthenticationRequired(true);
                    int i = Build.VERSION.SDK_INT;
                    int i2 = this.e;
                    if (i >= 30) {
                        keySize.setUserAuthenticationParameters(i2, 3);
                    } else {
                        keySize.setUserAuthenticationValidityDurationSeconds(i2);
                    }
                }
                if (Build.VERSION.SDK_INT >= 28 && this.f && this.g.getPackageManager().hasSystemFeature("android.hardware.strongbox_keystore")) {
                    keySize.setIsStrongBoxBacked(true);
                }
                this.b = keySize.build();
            }
            KeyGenParameterSpec keyGenParameterSpec = this.b;
            if (keyGenParameterSpec != null) {
                return new MasterKey(this.b, MasterKeys.getOrCreate(keyGenParameterSpec));
            }
            cs.h("KeyGenParameterSpec was null after build() check");
            return null;
        }

        public Builder setKeyGenParameterSpec(KeyGenParameterSpec keyGenParameterSpec) {
            if (this.c != null) {
                jj1.h("KeyGenParamSpec set after setting a KeyScheme");
                return null;
            }
            String keystoreAlias = keyGenParameterSpec.getKeystoreAlias();
            String str = this.a;
            if (str.equals(keystoreAlias)) {
                this.b = keyGenParameterSpec;
                return this;
            }
            kq0.k("KeyGenParamSpec's key alias does not match provided alias (", str, " vs ", keyGenParameterSpec.getKeystoreAlias());
            return null;
        }

        public Builder setKeyScheme(KeyScheme keyScheme) {
            if (keyScheme.ordinal() != 0) {
                v20.k(keyScheme, "Unsupported scheme: ");
                return null;
            }
            if (this.b == null) {
                this.c = keyScheme;
                return this;
            }
            jj1.h("KeyScheme set after setting a KeyGenParamSpec");
            return null;
        }

        public Builder setRequestStrongBoxBacked(boolean z) {
            this.f = z;
            return this;
        }

        public Builder setUserAuthenticationRequired(boolean z) {
            return setUserAuthenticationRequired(z, MasterKey.getDefaultAuthenticationValidityDurationSeconds());
        }

        public Builder setUserAuthenticationRequired(boolean z, int i) {
            this.d = z;
            this.e = i;
            return this;
        }

        public Builder(Context context) {
            this(context, MasterKey.DEFAULT_MASTER_KEY_ALIAS);
        }
    }
}
