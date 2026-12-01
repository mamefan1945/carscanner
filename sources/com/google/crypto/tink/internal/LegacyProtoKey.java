package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.or0;
import defpackage.p5;
import defpackage.pr0;
import java.security.GeneralSecurityException;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class LegacyProtoKey extends Key {
    public final ProtoKeySerialization a;
    public final Bytes b;

    public LegacyProtoKey(ProtoKeySerialization protoKeySerialization, @Nullable SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        Bytes legacyOutputPrefix;
        int i = or0.b[protoKeySerialization.getKeyMaterialType().ordinal()];
        if (i == 1 || i == 2) {
            SecretKeyAccess.requireAccess(secretKeyAccess);
        }
        this.a = protoKeySerialization;
        if (protoKeySerialization.getOutputPrefixType().equals(OutputPrefixType.RAW)) {
            legacyOutputPrefix = Bytes.copyFrom(new byte[0]);
        } else if (protoKeySerialization.getOutputPrefixType().equals(OutputPrefixType.TINK)) {
            legacyOutputPrefix = OutputPrefixUtil.getTinkOutputPrefix(protoKeySerialization.getIdRequirementOrNull().intValue());
        } else {
            if (!protoKeySerialization.getOutputPrefixType().equals(OutputPrefixType.LEGACY) && !protoKeySerialization.getOutputPrefixType().equals(OutputPrefixType.CRUNCHY)) {
                p5.j("Unknown output prefix type");
                throw null;
            }
            legacyOutputPrefix = OutputPrefixUtil.getLegacyOutputPrefix(protoKeySerialization.getIdRequirementOrNull().intValue());
        }
        this.b = legacyOutputPrefix;
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof LegacyProtoKey)) {
            return false;
        }
        ProtoKeySerialization protoKeySerialization = ((LegacyProtoKey) key).a;
        OutputPrefixType outputPrefixType = protoKeySerialization.getOutputPrefixType();
        ProtoKeySerialization protoKeySerialization2 = this.a;
        if (outputPrefixType.equals(protoKeySerialization2.getOutputPrefixType()) && protoKeySerialization.getKeyMaterialType().equals(protoKeySerialization2.getKeyMaterialType()) && protoKeySerialization.getTypeUrl().equals(protoKeySerialization2.getTypeUrl()) && Objects.equals(protoKeySerialization.getIdRequirementOrNull(), protoKeySerialization2.getIdRequirementOrNull())) {
            return com.google.crypto.tink.subtle.Bytes.equal(protoKeySerialization2.getValue().toByteArray(), protoKeySerialization.getValue().toByteArray());
        }
        return false;
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.a.getIdRequirementOrNull();
    }

    public Bytes getOutputPrefix() {
        return this.b;
    }

    @Override // com.google.crypto.tink.Key
    public Parameters getParameters() {
        ProtoKeySerialization protoKeySerialization = this.a;
        return new pr0(protoKeySerialization.getTypeUrl(), protoKeySerialization.getOutputPrefixType());
    }

    public ProtoKeySerialization getSerialization(@Nullable SecretKeyAccess secretKeyAccess) {
        int[] iArr = or0.b;
        ProtoKeySerialization protoKeySerialization = this.a;
        int i = iArr[protoKeySerialization.getKeyMaterialType().ordinal()];
        if (i != 1 && i != 2) {
            return protoKeySerialization;
        }
        SecretKeyAccess.requireAccess(secretKeyAccess);
        return protoKeySerialization;
    }
}
