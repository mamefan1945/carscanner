package com.google.crypto.tink.internal;

import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.errorprone.annotations.Immutable;
import defpackage.qr0;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class LegacyProtoParameters extends Parameters {
    public final ProtoParametersSerialization a;

    public LegacyProtoParameters(ProtoParametersSerialization protoParametersSerialization) {
        this.a = protoParametersSerialization;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof LegacyProtoParameters)) {
            return false;
        }
        ProtoParametersSerialization protoParametersSerialization = ((LegacyProtoParameters) obj).a;
        ProtoParametersSerialization protoParametersSerialization2 = this.a;
        return protoParametersSerialization2.getKeyTemplate().getOutputPrefixType().equals(protoParametersSerialization.getKeyTemplate().getOutputPrefixType()) && protoParametersSerialization2.getKeyTemplate().getTypeUrl().equals(protoParametersSerialization.getKeyTemplate().getTypeUrl()) && protoParametersSerialization2.getKeyTemplate().getValue().equals(protoParametersSerialization.getKeyTemplate().getValue());
    }

    public ProtoParametersSerialization getSerialization() {
        return this.a;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.a.getKeyTemplate().getOutputPrefixType() != OutputPrefixType.RAW;
    }

    public final int hashCode() {
        ProtoParametersSerialization protoParametersSerialization = this.a;
        return Objects.hash(protoParametersSerialization.getKeyTemplate(), protoParametersSerialization.getObjectIdentifier());
    }

    public final String toString() {
        String str;
        ProtoParametersSerialization protoParametersSerialization = this.a;
        String typeUrl = protoParametersSerialization.getKeyTemplate().getTypeUrl();
        int i = qr0.a[protoParametersSerialization.getKeyTemplate().getOutputPrefixType().ordinal()];
        if (i == 1) {
            str = "TINK";
        } else if (i == 2) {
            str = "LEGACY";
        } else if (i != 3) {
            str = i != 4 ? "UNKNOWN" : "CRUNCHY";
        } else {
            str = "RAW";
        }
        return "(typeUrl=" + typeUrl + ", outputPrefixType=" + str + ")";
    }
}
