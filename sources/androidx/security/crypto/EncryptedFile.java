package androidx.security.crypto;

import android.content.Context;
import com.google.crypto.tink.KeyTemplates;
import com.google.crypto.tink.StreamingAead;
import com.google.crypto.tink.integration.android.AndroidKeysetManager;
import com.google.crypto.tink.integration.android.AndroidKeystoreKmsClient;
import com.google.crypto.tink.streamingaead.StreamingAeadConfig;
import defpackage.g50;
import defpackage.h50;
import defpackage.v20;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class EncryptedFile {
    public final File a;
    public final StreamingAead b;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class FileEncryptionScheme {
        public static final FileEncryptionScheme AES256_GCM_HKDF_4KB;
        public static final /* synthetic */ FileEncryptionScheme[] a;

        static {
            FileEncryptionScheme fileEncryptionScheme = new FileEncryptionScheme("AES256_GCM_HKDF_4KB", 0);
            AES256_GCM_HKDF_4KB = fileEncryptionScheme;
            a = new FileEncryptionScheme[]{fileEncryptionScheme};
        }

        public static FileEncryptionScheme valueOf(String str) {
            return (FileEncryptionScheme) Enum.valueOf(FileEncryptionScheme.class, str);
        }

        public static FileEncryptionScheme[] values() {
            return (FileEncryptionScheme[]) a.clone();
        }
    }

    public EncryptedFile(File file, StreamingAead streamingAead) {
        this.a = file;
        this.b = streamingAead;
    }

    public FileInputStream openFileInput() throws FileNotFoundException {
        File file = this.a;
        if (file.exists()) {
            FileInputStream fileInputStream = new FileInputStream(file);
            return new g50(fileInputStream.getFD(), this.b.newDecryptingStream(fileInputStream, file.getName().getBytes(StandardCharsets.UTF_8)));
        }
        throw new FileNotFoundException("file doesn't exist: " + file.getName());
    }

    public FileOutputStream openFileOutput() throws IOException {
        File file = this.a;
        if (file.exists()) {
            v20.g(file.getName(), "output file already exists, please use a new file: ");
            return null;
        }
        FileOutputStream fileOutputStream = new FileOutputStream(file);
        return new h50(fileOutputStream.getFD(), this.b.newEncryptingStream(fileOutputStream, file.getName().getBytes(StandardCharsets.UTF_8)));
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class Builder {
        public static final Object g = new Object();
        public final File a;
        public final FileEncryptionScheme b;
        public final Context c;
        public final String d;
        public String e = "__androidx_security_crypto_encrypted_file_pref__";
        public String f = "__androidx_security_crypto_encrypted_file_keyset__";

        public Builder(Context context, File file, MasterKey masterKey, FileEncryptionScheme fileEncryptionScheme) {
            this.a = file;
            this.b = fileEncryptionScheme;
            this.c = context.getApplicationContext();
            this.d = masterKey.a;
        }

        public EncryptedFile build() throws GeneralSecurityException {
            AndroidKeysetManager androidKeysetManagerBuild;
            StreamingAeadConfig.register();
            AndroidKeysetManager.Builder builder = new AndroidKeysetManager.Builder();
            this.b.getClass();
            AndroidKeysetManager.Builder builderWithMasterKeyUri = builder.withKeyTemplate(KeyTemplates.get("AES256_GCM_HKDF_4KB")).withSharedPref(this.c, this.f, this.e).withMasterKeyUri(AndroidKeystoreKmsClient.PREFIX + this.d);
            synchronized (g) {
                androidKeysetManagerBuild = builderWithMasterKeyUri.build();
            }
            return new EncryptedFile(this.a, (StreamingAead) androidKeysetManagerBuild.getKeysetHandle().getPrimitive(StreamingAead.class));
        }

        public Builder setKeysetAlias(String str) {
            this.f = str;
            return this;
        }

        public Builder setKeysetPrefName(String str) {
            this.e = str;
            return this;
        }

        @Deprecated
        public Builder(File file, Context context, String str, FileEncryptionScheme fileEncryptionScheme) {
            this.a = file;
            this.b = fileEncryptionScheme;
            this.c = context.getApplicationContext();
            this.d = str;
        }
    }
}
