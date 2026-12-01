package com.google.crypto.tink;

import com.google.crypto.tink.proto.KeysetInfo;
import defpackage.cs;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LegacyKeysetSerialization {
    private LegacyKeysetSerialization() {
    }

    public static KeysetInfo getKeysetInfo(KeysetHandle keysetHandle) {
        return keysetHandle.getKeysetInfo();
    }

    public static KeysetHandle parseEncryptedKeyset(KeysetReader keysetReader, Aead aead, byte[] bArr) {
        return KeysetHandle.readWithAssociatedData(keysetReader, aead, bArr);
    }

    public static KeysetHandle parseKeyset(KeysetReader keysetReader, SecretKeyAccess secretKeyAccess) {
        if (secretKeyAccess != null) {
            return CleartextKeysetHandle.read(keysetReader);
        }
        cs.h("SecretKeyAccess cannot be null");
        return null;
    }

    public static KeysetHandle parseKeysetWithoutSecret(KeysetReader keysetReader) {
        return KeysetHandle.readNoSecret(keysetReader);
    }

    public static void serializeEncryptedKeyset(KeysetHandle keysetHandle, KeysetWriter keysetWriter, Aead aead, byte[] bArr) {
        keysetHandle.writeWithAssociatedData(keysetWriter, aead, bArr);
    }

    public static void serializeKeyset(KeysetHandle keysetHandle, KeysetWriter keysetWriter, SecretKeyAccess secretKeyAccess) {
        if (secretKeyAccess != null) {
            CleartextKeysetHandle.write(keysetHandle, keysetWriter);
        } else {
            cs.h("SecretKeyAccess cannot be null");
        }
    }

    public static void serializeKeysetWithoutSecret(KeysetHandle keysetHandle, KeysetWriter keysetWriter) throws GeneralSecurityException {
        keysetHandle.writeNoSecret(keysetWriter);
    }
}
