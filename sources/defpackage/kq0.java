package defpackage;

import androidx.concurrent.futures.CallbackToFutureAdapter;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KmsClients;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.aead.AeadConfig;
import com.google.crypto.tink.aead.KmsAeadKeyManager;
import com.google.crypto.tink.aead.KmsEnvelopeAead;
import com.google.crypto.tink.aead.KmsEnvelopeAeadKeyManager;
import com.google.crypto.tink.aead.LegacyKmsAeadKey;
import com.google.crypto.tink.aead.LegacyKmsAeadParameters;
import com.google.crypto.tink.aead.LegacyKmsEnvelopeAeadKey;
import com.google.crypto.tink.aead.LegacyKmsEnvelopeAeadParameters;
import com.google.crypto.tink.aead.LegacyKmsEnvelopeAeadProtoSerialization;
import com.google.crypto.tink.aead.a;
import com.google.crypto.tink.aead.internal.LegacyFullAead;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Serialization;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.mac.internal.LegacyFullMac;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.KmsAeadKey;
import com.google.crypto.tink.proto.KmsAeadKeyFormat;
import com.google.crypto.tink.proto.KmsEnvelopeAeadKey;
import com.google.crypto.tink.proto.KmsEnvelopeAeadKeyFormat;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import java.security.GeneralSecurityException;
import java.util.NoSuchElementException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class kq0 implements PrimitiveConstructor.PrimitiveConstructionFunction, ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction, KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction, CallbackToFutureAdapter.Resolver, TinkBugException.ThrowingSupplier {
    public final /* synthetic */ byte a;

    public /* synthetic */ kq0(byte b) {
        this.a = b;
    }

    public static /* synthetic */ void g() {
        throw new UnsupportedOperationException();
    }

    public static /* synthetic */ void h(int i, String str) {
        throw new IllegalArgumentException(str + i);
    }

    public static /* synthetic */ void i(Object obj, Object obj2) {
        StringBuilder sb = new StringBuilder();
        sb.append(obj);
        sb.append(obj2);
        throw new IllegalArgumentException(sb.toString().toString());
    }

    public static /* synthetic */ void j(Object obj, String str) {
        throw new RuntimeException(str + obj);
    }

    public static /* synthetic */ void k(String str, Object obj, Object obj2, Object obj3) {
        throw new IllegalArgumentException(str + obj + obj2 + obj3);
    }

    public static /* synthetic */ void l(String str, Object obj, Object obj2, Object obj3, Object obj4) {
        throw new IllegalStateException((str + obj + obj2 + obj3 + obj4).toString());
    }

    public static /* synthetic */ void m(String str, Throwable th) throws GeneralSecurityException {
        throw new GeneralSecurityException(str, th);
    }

    public static /* synthetic */ void n(StringBuilder sb, int i) {
        sb.append(i);
        throw new IndexOutOfBoundsException(sb.toString());
    }

    public static /* synthetic */ void o(StringBuilder sb, Object obj) {
        sb.append(obj);
        throw new IllegalStateException(sb.toString());
    }

    public static /* synthetic */ void p() {
        throw new NoSuchElementException();
    }

    public static /* synthetic */ void q(String str, Object obj, Object obj2, Object obj3) {
        throw new IllegalStateException(str + obj + obj2 + obj3);
    }

    public static /* synthetic */ void r(String str, Object obj, Object obj2, Object obj3) {
        throw new IllegalArgumentException((str + obj + obj2 + obj3).toString());
    }

    @Override // androidx.concurrent.futures.CallbackToFutureAdapter.Resolver
    public Object a(CallbackToFutureAdapter.Completer completer) {
        completer.setException(new IllegalStateException("Expedited WorkRequests require a ListenableWorker to provide an implementation for`getForegroundInfoAsync()`"));
        return "default failing getForegroundInfoAsync";
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) {
        switch (this.a) {
            case 7:
                LegacyKmsAeadKey legacyKmsAeadKey = (LegacyKmsAeadKey) key;
                return ProtoKeySerialization.create(AeadConfig.KMS_AEAD_TYPE_URL, KmsAeadKey.newBuilder().setParams(KmsAeadKeyFormat.newBuilder().setKeyUri(legacyKmsAeadKey.getParameters().keyUri()).build()).build().toByteString(), KeyData.KeyMaterialType.REMOTE, a.a(legacyKmsAeadKey.getParameters().variant()), legacyKmsAeadKey.getIdRequirementOrNull());
            case 11:
                LegacyKmsEnvelopeAeadKey legacyKmsEnvelopeAeadKey = (LegacyKmsEnvelopeAeadKey) key;
                ParametersSerializer parametersSerializer = LegacyKmsEnvelopeAeadProtoSerialization.a;
                return ProtoKeySerialization.create(AeadConfig.KMS_ENVELOPE_AEAD_TYPE_URL, KmsEnvelopeAeadKey.newBuilder().setParams(LegacyKmsEnvelopeAeadProtoSerialization.b(legacyKmsEnvelopeAeadKey.getParameters())).build().toByteString(), KeyData.KeyMaterialType.REMOTE, LegacyKmsEnvelopeAeadProtoSerialization.c(legacyKmsEnvelopeAeadKey.getParameters().getVariant()), legacyKmsEnvelopeAeadKey.getIdRequirementOrNull());
            default:
                return ((LegacyProtoKey) key).getSerialization(secretKeyAccess);
        }
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor.PrimitiveConstructionFunction
    public Object c(Key key) {
        switch (this.a) {
            case 3:
                LegacyKmsAeadKey legacyKmsAeadKey = (LegacyKmsAeadKey) key;
                PrimitiveConstructor primitiveConstructor = KmsAeadKeyManager.a;
                return LegacyFullAead.create(KmsClients.get(legacyKmsAeadKey.getParameters().keyUri()).getAead(legacyKmsAeadKey.getParameters().keyUri()), legacyKmsAeadKey.getOutputPrefix());
            case 4:
                LegacyKmsEnvelopeAeadKey legacyKmsEnvelopeAeadKey = (LegacyKmsEnvelopeAeadKey) key;
                KeyManager keyManager = KmsEnvelopeAeadKeyManager.a;
                String kekUri = legacyKmsEnvelopeAeadKey.getParameters().getKekUri();
                return LegacyFullAead.create(KmsEnvelopeAead.create(legacyKmsEnvelopeAeadKey.getParameters().getDekParametersForNewKeys(), KmsClients.get(kekUri).getAead(kekUri)), legacyKmsEnvelopeAeadKey.getOutputPrefix());
            default:
                return LegacyFullMac.create((LegacyProtoKey) key);
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        switch (this.a) {
            case 6:
                if (!b2.y(protoParametersSerialization, AeadConfig.KMS_AEAD_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to LegacyKmsAeadProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    return LegacyKmsAeadParameters.create(KmsAeadKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry()).getKeyUri(), a.b(protoParametersSerialization.getKeyTemplate().getOutputPrefixType()));
                } catch (InvalidProtocolBufferException e) {
                    m("Parsing KmsAeadKeyFormat failed: ", e);
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer = LegacyKmsEnvelopeAeadProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, AeadConfig.KMS_ENVELOPE_AEAD_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to LegacyKmsEnvelopeAeadProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    return LegacyKmsEnvelopeAeadProtoSerialization.a(KmsEnvelopeAeadKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry()), protoParametersSerialization.getKeyTemplate().getOutputPrefixType());
                } catch (InvalidProtocolBufferException e2) {
                    m("Parsing KmsEnvelopeAeadKeyFormat failed: ", e2);
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) {
        switch (this.a) {
            case 5:
                LegacyKmsAeadParameters legacyKmsAeadParameters = (LegacyKmsAeadParameters) parameters;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(AeadConfig.KMS_AEAD_TYPE_URL).setValue(KmsAeadKeyFormat.newBuilder().setKeyUri(legacyKmsAeadParameters.keyUri()).build().toByteString()).setOutputPrefixType(a.a(legacyKmsAeadParameters.variant())).build());
            default:
                LegacyKmsEnvelopeAeadParameters legacyKmsEnvelopeAeadParameters = (LegacyKmsEnvelopeAeadParameters) parameters;
                ParametersSerializer parametersSerializer = LegacyKmsEnvelopeAeadProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(AeadConfig.KMS_ENVELOPE_AEAD_TYPE_URL).setValue(LegacyKmsEnvelopeAeadProtoSerialization.b(legacyKmsEnvelopeAeadParameters).toByteString()).setOutputPrefixType(LegacyKmsEnvelopeAeadProtoSerialization.c(legacyKmsEnvelopeAeadParameters.getVariant())).build());
        }
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        switch (this.a) {
            case 8:
                if (!protoKeySerialization.getTypeUrl().equals(AeadConfig.KMS_AEAD_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to LegacyKmsAeadProtoSerialization.parseKey");
                    return null;
                }
                try {
                    KmsAeadKey from = KmsAeadKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() == 0) {
                        return LegacyKmsAeadKey.create(LegacyKmsAeadParameters.create(from.getParams().getKeyUri(), a.b(protoKeySerialization.getOutputPrefixType())), protoKeySerialization.getIdRequirementOrNull());
                    }
                    throw new GeneralSecurityException("KmsAeadKey are only accepted with version 0, got " + from);
                } catch (InvalidProtocolBufferException e) {
                    m("Parsing KmsAeadKey failed: ", e);
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer = LegacyKmsEnvelopeAeadProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(AeadConfig.KMS_ENVELOPE_AEAD_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to LegacyKmsEnvelopeAeadProtoSerialization.parseKey");
                    return null;
                }
                try {
                    KmsEnvelopeAeadKey from2 = KmsEnvelopeAeadKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() == 0) {
                        return LegacyKmsEnvelopeAeadKey.create(LegacyKmsEnvelopeAeadProtoSerialization.a(from2.getParams(), protoKeySerialization.getOutputPrefixType()), protoKeySerialization.getIdRequirementOrNull());
                    }
                    throw new GeneralSecurityException("KmsEnvelopeAeadKeys are only accepted with version 0, got " + from2);
                } catch (InvalidProtocolBufferException e2) {
                    m("Parsing KmsEnvelopeAeadKey failed: ", e2);
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        MutableSerializationRegistry mutableSerializationRegistry = new MutableSerializationRegistry();
        mutableSerializationRegistry.registerKeySerializer(KeySerializer.create(new kq0((byte) 25), LegacyProtoKey.class, ProtoKeySerialization.class));
        return mutableSerializationRegistry;
    }
}
