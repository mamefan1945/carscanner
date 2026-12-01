package com.google.crypto.tink;

import com.google.crypto.tink.internal.MonitoringAnnotations;
import com.google.crypto.tink.proto.Keyset;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CleartextKeysetHandle {
    private CleartextKeysetHandle() {
    }

    @Deprecated
    public static KeysetHandle fromKeyset(Keyset keyset) {
        return KeysetHandle.d(keyset);
    }

    @Deprecated
    public static Keyset getKeyset(KeysetHandle keysetHandle) {
        return keysetHandle.a;
    }

    @Deprecated
    public static final KeysetHandle parseFrom(byte[] bArr) throws GeneralSecurityException {
        try {
            return KeysetHandle.d(Keyset.parseFrom(bArr, ExtensionRegistryLite.getEmptyRegistry()));
        } catch (InvalidProtocolBufferException unused) {
            p5.j("invalid keyset");
            return null;
        }
    }

    @Deprecated
    public static KeysetHandle read(KeysetReader keysetReader, Map<String, String> map) throws GeneralSecurityException {
        Keyset keyset = keysetReader.read();
        MonitoringAnnotations monitoringAnnotationsBuild = MonitoringAnnotations.newBuilder().addAll(map).build();
        KeysetHandle.a(keyset);
        return new KeysetHandle(keyset, KeysetHandle.e(keyset), monitoringAnnotationsBuild);
    }

    public static void write(KeysetHandle keysetHandle, KeysetWriter keysetWriter) {
        keysetWriter.write(keysetHandle.a);
    }

    public static KeysetHandle read(KeysetReader keysetReader) {
        return KeysetHandle.d(keysetReader.read());
    }
}
