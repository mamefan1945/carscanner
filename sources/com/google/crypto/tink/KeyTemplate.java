package com.google.crypto.tink;

import com.google.crypto.tink.internal.LegacyProtoParameters;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.errorprone.annotations.Immutable;
import defpackage.jj1;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class KeyTemplate {
    public final com.google.crypto.tink.proto.KeyTemplate a;
    public final Parameters b;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class OutputPrefixType {
        public static final OutputPrefixType CRUNCHY;
        public static final OutputPrefixType LEGACY;
        public static final OutputPrefixType RAW;
        public static final OutputPrefixType TINK;
        public static final /* synthetic */ OutputPrefixType[] a;

        static {
            OutputPrefixType outputPrefixType = new OutputPrefixType("TINK", 0);
            TINK = outputPrefixType;
            OutputPrefixType outputPrefixType2 = new OutputPrefixType("LEGACY", 1);
            LEGACY = outputPrefixType2;
            OutputPrefixType outputPrefixType3 = new OutputPrefixType("RAW", 2);
            RAW = outputPrefixType3;
            OutputPrefixType outputPrefixType4 = new OutputPrefixType("CRUNCHY", 3);
            CRUNCHY = outputPrefixType4;
            a = new OutputPrefixType[]{outputPrefixType, outputPrefixType2, outputPrefixType3, outputPrefixType4};
        }

        public static OutputPrefixType valueOf(String str) {
            return (OutputPrefixType) Enum.valueOf(OutputPrefixType.class, str);
        }

        public static OutputPrefixType[] values() {
            return (OutputPrefixType[]) a.clone();
        }
    }

    public KeyTemplate(com.google.crypto.tink.proto.KeyTemplate keyTemplate) {
        this.a = keyTemplate;
        this.b = null;
    }

    public static OutputPrefixType a(com.google.crypto.tink.proto.OutputPrefixType outputPrefixType) {
        int i = a.a[outputPrefixType.ordinal()];
        if (i == 1) {
            return OutputPrefixType.TINK;
        }
        if (i == 2) {
            return OutputPrefixType.LEGACY;
        }
        if (i == 3) {
            return OutputPrefixType.RAW;
        }
        if (i == 4) {
            return OutputPrefixType.CRUNCHY;
        }
        jj1.h("Unknown output prefix type");
        return null;
    }

    @Deprecated
    public static KeyTemplate create(String str, byte[] bArr, OutputPrefixType outputPrefixType) {
        return new KeyTemplate(com.google.crypto.tink.proto.KeyTemplate.newBuilder().setTypeUrl(str).setValue(ByteString.copyFrom(bArr)).setOutputPrefixType(d(outputPrefixType)).build());
    }

    public static KeyTemplate createFrom(Parameters parameters) {
        return new KeyTemplate(parameters);
    }

    public static com.google.crypto.tink.proto.OutputPrefixType d(OutputPrefixType outputPrefixType) {
        int i = a.b[outputPrefixType.ordinal()];
        if (i == 1) {
            return com.google.crypto.tink.proto.OutputPrefixType.TINK;
        }
        if (i == 2) {
            return com.google.crypto.tink.proto.OutputPrefixType.LEGACY;
        }
        if (i == 3) {
            return com.google.crypto.tink.proto.OutputPrefixType.RAW;
        }
        if (i == 4) {
            return com.google.crypto.tink.proto.OutputPrefixType.CRUNCHY;
        }
        jj1.h("Unknown output prefix type");
        return null;
    }

    public final com.google.crypto.tink.proto.KeyTemplate b() {
        try {
            return c();
        } catch (GeneralSecurityException e) {
            throw new TinkBugException("Parsing parameters failed in getProto(). You probably want to call some Tink register function for " + this.b, e);
        }
    }

    public final com.google.crypto.tink.proto.KeyTemplate c() {
        com.google.crypto.tink.proto.KeyTemplate keyTemplate = this.a;
        if (keyTemplate != null) {
            return keyTemplate;
        }
        Parameters parameters = this.b;
        return parameters instanceof LegacyProtoParameters ? ((LegacyProtoParameters) parameters).getSerialization().getKeyTemplate() : ((ProtoParametersSerialization) MutableSerializationRegistry.globalInstance().serializeParameters(parameters, ProtoParametersSerialization.class)).getKeyTemplate();
    }

    @Deprecated
    public OutputPrefixType getOutputPrefixType() {
        return a(b().getOutputPrefixType());
    }

    @Deprecated
    public String getTypeUrl() {
        return b().getTypeUrl();
    }

    @Deprecated
    public byte[] getValue() {
        return b().getValue().toByteArray();
    }

    public Parameters toParameters() {
        Parameters parameters = this.b;
        return parameters != null ? parameters : TinkProtoParametersFormat.parse(b().toByteArray());
    }

    public KeyTemplate(Parameters parameters) {
        this.a = null;
        this.b = parameters;
    }
}
