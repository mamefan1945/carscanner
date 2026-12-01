package com.google.crypto.tink.tinkkey;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.TinkProtoParametersFormat;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.KeyTemplateProtoConverter;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.tinkkey.internal.ProtoKey;
import com.google.errorprone.annotations.Immutable;
import defpackage.kq0;
import defpackage.p5;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public class KeyHandle {
    public final TinkKey a;
    public final KeyStatusType b;
    public final int c;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class KeyStatusType {
        public static final KeyStatusType DESTROYED;
        public static final KeyStatusType DISABLED;
        public static final KeyStatusType ENABLED;
        public static final /* synthetic */ KeyStatusType[] a;

        static {
            KeyStatusType keyStatusType = new KeyStatusType("ENABLED", 0);
            ENABLED = keyStatusType;
            KeyStatusType keyStatusType2 = new KeyStatusType("DISABLED", 1);
            DISABLED = keyStatusType2;
            KeyStatusType keyStatusType3 = new KeyStatusType("DESTROYED", 2);
            DESTROYED = keyStatusType3;
            a = new KeyStatusType[]{keyStatusType, keyStatusType2, keyStatusType3};
        }

        public static KeyStatusType valueOf(String str) {
            return (KeyStatusType) Enum.valueOf(KeyStatusType.class, str);
        }

        public static KeyStatusType[] values() {
            return (KeyStatusType[]) a.clone();
        }
    }

    private KeyHandle(TinkKey tinkKey) {
        this.a = tinkKey;
        this.b = KeyStatusType.ENABLED;
        this.c = Util.randKeyId();
    }

    public static KeyHandle createFromKey(TinkKey tinkKey, KeyAccess keyAccess) throws GeneralSecurityException {
        KeyHandle keyHandle = new KeyHandle(tinkKey);
        if (!keyHandle.hasSecret() || keyAccess.canAccessSecret()) {
            return keyHandle;
        }
        p5.j("No access");
        return null;
    }

    public static KeyHandle generateNew(KeyTemplate keyTemplate) throws GeneralSecurityException {
        try {
            com.google.crypto.tink.proto.KeyTemplate from = com.google.crypto.tink.proto.KeyTemplate.parseFrom(TinkProtoParametersFormat.serialize(keyTemplate.toParameters()), ExtensionRegistryLite.getEmptyRegistry());
            KeyManager<?> untypedKeyManager = KeyManagerRegistry.globalInstance().getUntypedKeyManager(from.getTypeUrl());
            if (KeyManagerRegistry.globalInstance().isNewKeyAllowed(from.getTypeUrl())) {
                return new KeyHandle(new ProtoKey(untypedKeyManager.newKeyData(from.getValue()), KeyTemplateProtoConverter.getOutputPrefixType(keyTemplate)));
            }
            throw new GeneralSecurityException("newKey-operation not permitted for key type " + from.getTypeUrl());
        } catch (InvalidProtocolBufferException e) {
            kq0.m("Failed to parse serialized parameters", e);
            return null;
        }
    }

    public int getId() {
        return this.c;
    }

    public TinkKey getKey(KeyAccess keyAccess) throws GeneralSecurityException {
        if (!hasSecret() || keyAccess.canAccessSecret()) {
            return this.a;
        }
        p5.j("No access");
        return null;
    }

    public KeyTemplate getKeyTemplate() {
        return this.a.getKeyTemplate();
    }

    public KeyStatusType getStatus() {
        return this.b;
    }

    public boolean hasSecret() {
        return this.a.hasSecret();
    }

    public KeyHandle(TinkKey tinkKey, KeyStatusType keyStatusType, int i) {
        this.a = tinkKey;
        this.b = keyStatusType;
        this.c = i;
    }

    public static KeyHandle createFromKey(KeyData keyData, KeyTemplate.OutputPrefixType outputPrefixType) {
        return new KeyHandle(new ProtoKey(keyData, outputPrefixType));
    }
}
