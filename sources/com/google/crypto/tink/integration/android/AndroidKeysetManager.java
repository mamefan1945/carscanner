package com.google.crypto.tink.integration.android;

import android.content.Context;
import android.preference.PreferenceManager;
import android.util.Log;
import com.google.crypto.tink.Aead;
import com.google.crypto.tink.BinaryKeysetReader;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.KeysetHandle;
import com.google.crypto.tink.KeysetManager;
import com.google.crypto.tink.LegacyKeysetSerialization;
import com.google.crypto.tink.TinkProtoParametersFormat;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.subtle.Hex;
import defpackage.b2;
import defpackage.jj1;
import java.io.CharConversionException;
import java.io.IOException;
import java.security.GeneralSecurityException;
import java.security.KeyStoreException;
import java.security.ProviderException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AndroidKeysetManager {
    public static final Object d = new Object();
    public final SharedPrefKeysetWriter a;
    public final Aead b;
    public KeysetManager c;

    public AndroidKeysetManager(Builder builder) {
        this.a = new SharedPrefKeysetWriter(builder.a, builder.b, builder.c);
        this.b = builder.e;
        this.c = builder.i;
    }

    public static void a(KeysetHandle keysetHandle, SharedPrefKeysetWriter sharedPrefKeysetWriter, Aead aead) throws GeneralSecurityException {
        try {
            if (aead != null) {
                LegacyKeysetSerialization.serializeEncryptedKeyset(keysetHandle, sharedPrefKeysetWriter, aead, new byte[0]);
            } else {
                LegacyKeysetSerialization.serializeKeyset(keysetHandle, sharedPrefKeysetWriter, InsecureSecretKeyAccess.get());
            }
        } catch (IOException e) {
            throw new GeneralSecurityException(e);
        }
    }

    public synchronized AndroidKeysetManager add(KeyTemplate keyTemplate) {
        KeysetManager keysetManagerAdd = this.c.add(keyTemplate);
        this.c = keysetManagerAdd;
        a(keysetManagerAdd.getKeysetHandle(), this.a, this.b);
        return this;
    }

    public synchronized AndroidKeysetManager delete(int i) {
        KeysetManager keysetManagerDelete = this.c.delete(i);
        this.c = keysetManagerDelete;
        a(keysetManagerDelete.getKeysetHandle(), this.a, this.b);
        return this;
    }

    public synchronized AndroidKeysetManager destroy(int i) {
        KeysetManager keysetManagerDestroy = this.c.destroy(i);
        this.c = keysetManagerDestroy;
        a(keysetManagerDestroy.getKeysetHandle(), this.a, this.b);
        return this;
    }

    public synchronized AndroidKeysetManager disable(int i) {
        KeysetManager keysetManagerDisable = this.c.disable(i);
        this.c = keysetManagerDisable;
        a(keysetManagerDisable.getKeysetHandle(), this.a, this.b);
        return this;
    }

    public synchronized AndroidKeysetManager enable(int i) {
        KeysetManager keysetManagerEnable = this.c.enable(i);
        this.c = keysetManagerEnable;
        a(keysetManagerEnable.getKeysetHandle(), this.a, this.b);
        return this;
    }

    public synchronized KeysetHandle getKeysetHandle() {
        return this.c.getKeysetHandle();
    }

    public synchronized boolean isUsingKeystore() {
        return this.b != null;
    }

    @Deprecated
    public synchronized AndroidKeysetManager promote(int i) {
        return setPrimary(i);
    }

    @Deprecated
    public synchronized AndroidKeysetManager rotate(KeyTemplate keyTemplate) {
        KeysetManager keysetManagerRotate = this.c.rotate(keyTemplate);
        this.c = keysetManagerRotate;
        a(keysetManagerRotate.getKeysetHandle(), this.a, this.b);
        return this;
    }

    public synchronized AndroidKeysetManager setPrimary(int i) {
        KeysetManager primary = this.c.setPrimary(i);
        this.c = primary;
        a(primary.getKeysetHandle(), this.a, this.b);
        return this;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Context a = null;
        public String b = null;
        public String c = null;
        public String d = null;
        public Aead e = null;
        public boolean f = true;
        public com.google.crypto.tink.KeyTemplate g = null;
        public KeyTemplate h = null;
        public KeysetManager i;

        public final KeysetManager a(byte[] bArr) {
            try {
                this.e = new AndroidKeystoreKmsClient().getAead(this.d);
                try {
                    return KeysetManager.withKeysetHandle(LegacyKeysetSerialization.parseEncryptedKeyset(BinaryKeysetReader.withBytes(bArr), this.e, new byte[0]));
                } catch (IOException | GeneralSecurityException e) {
                    try {
                        return KeysetManager.withKeysetHandle(LegacyKeysetSerialization.parseKeyset(BinaryKeysetReader.withBytes(bArr), InsecureSecretKeyAccess.get()));
                    } catch (IOException unused) {
                        throw e;
                    }
                }
            } catch (GeneralSecurityException | ProviderException e2) {
                try {
                    KeysetManager keysetManagerWithKeysetHandle = KeysetManager.withKeysetHandle(LegacyKeysetSerialization.parseKeyset(BinaryKeysetReader.withBytes(bArr), InsecureSecretKeyAccess.get()));
                    Log.w("AndroidKeysetManager", "cannot use Android Keystore, it'll be disabled", e2);
                    return keysetManagerWithKeysetHandle;
                } catch (IOException unused2) {
                    throw e2;
                }
            }
        }

        public final Aead b() throws KeyStoreException {
            AndroidKeystoreKmsClient androidKeystoreKmsClient = new AndroidKeystoreKmsClient();
            try {
                boolean zA = AndroidKeystoreKmsClient.a(this.d);
                try {
                    return androidKeystoreKmsClient.getAead(this.d);
                } catch (GeneralSecurityException | ProviderException e) {
                    if (!zA) {
                        throw new KeyStoreException(b2.q("the master key ", this.d, " exists but is unusable"), e);
                    }
                    Log.w("AndroidKeysetManager", "cannot use Android Keystore, it'll be disabled", e);
                    return null;
                }
            } catch (GeneralSecurityException | ProviderException e2) {
                Log.w("AndroidKeysetManager", "cannot use Android Keystore, it'll be disabled", e2);
                return null;
            }
        }

        public synchronized AndroidKeysetManager build() {
            AndroidKeysetManager androidKeysetManager;
            try {
                if (this.b == null) {
                    throw new IllegalArgumentException("keysetName cannot be null");
                }
                KeyTemplate keyTemplate = this.h;
                if (keyTemplate != null && this.g == null) {
                    this.g = com.google.crypto.tink.KeyTemplate.createFrom(TinkProtoParametersFormat.parse(keyTemplate.toByteArray()));
                }
                synchronized (AndroidKeysetManager.d) {
                    try {
                        Context context = this.a;
                        String str = this.b;
                        String str2 = this.c;
                        byte[] bArrDecode = null;
                        if (str != null) {
                            Context applicationContext = context.getApplicationContext();
                            try {
                                String string = (str2 == null ? PreferenceManager.getDefaultSharedPreferences(applicationContext) : applicationContext.getSharedPreferences(str2, 0)).getString(str, null);
                                if (string != null) {
                                    bArrDecode = Hex.decode(string);
                                }
                            } catch (ClassCastException | IllegalArgumentException unused) {
                                throw new CharConversionException(b2.q("can't read keyset; the pref value ", str, " is not a valid hex string"));
                            }
                        } else {
                            jj1.h("keysetName cannot be null");
                        }
                        String str3 = this.d;
                        if (bArrDecode == null) {
                            if (str3 != null) {
                                this.e = b();
                            }
                            com.google.crypto.tink.KeyTemplate keyTemplate2 = this.g;
                            if (keyTemplate2 == null) {
                                throw new GeneralSecurityException("cannot read or generate keyset");
                            }
                            KeysetHandle keysetHandleGenerateNew = KeysetHandle.generateNew(keyTemplate2);
                            AndroidKeysetManager.a(keysetHandleGenerateNew, new SharedPrefKeysetWriter(this.a, this.b, this.c), this.e);
                            this.i = KeysetManager.withKeysetHandle(keysetHandleGenerateNew);
                        } else if (str3 != null) {
                            this.i = a(bArrDecode);
                        } else {
                            this.i = KeysetManager.withKeysetHandle(LegacyKeysetSerialization.parseKeyset(BinaryKeysetReader.withBytes(bArrDecode), InsecureSecretKeyAccess.get()));
                        }
                        androidKeysetManager = new AndroidKeysetManager(this);
                    } catch (Throwable th) {
                        throw th;
                    }
                }
            } catch (Throwable th2) {
                throw th2;
            }
            return androidKeysetManager;
        }

        @Deprecated
        public Builder doNotUseKeystore() {
            this.d = null;
            this.f = false;
            return this;
        }

        public Builder withKeyTemplate(KeyTemplate keyTemplate) {
            this.h = keyTemplate;
            return this;
        }

        public Builder withMasterKeyUri(String str) {
            if (!str.startsWith(AndroidKeystoreKmsClient.PREFIX)) {
                jj1.h("key URI must start with android-keystore://");
                return null;
            }
            if (this.f) {
                this.d = str;
                return this;
            }
            jj1.h("cannot call withMasterKeyUri() after calling doNotUseKeystore()");
            return null;
        }

        public Builder withSharedPref(Context context, String str, String str2) {
            if (context == null) {
                jj1.h("need an Android context");
                return null;
            }
            if (str == null) {
                jj1.h("need a keyset name");
                return null;
            }
            this.a = context;
            this.b = str;
            this.c = str2;
            return this;
        }

        public Builder withKeyTemplate(com.google.crypto.tink.KeyTemplate keyTemplate) {
            this.g = keyTemplate;
            return this;
        }
    }

    public synchronized AndroidKeysetManager add(com.google.crypto.tink.KeyTemplate keyTemplate) {
        KeysetManager keysetManagerAdd = this.c.add(keyTemplate);
        this.c = keysetManagerAdd;
        a(keysetManagerAdd.getKeysetHandle(), this.a, this.b);
        return this;
    }
}
