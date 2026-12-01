package defpackage;

import android.text.Editable;
import androidx.arch.core.util.Function;
import androidx.constraintlayout.core.state.Interpolator;
import androidx.transition.Transition;
import androidx.transition.l;
import androidx.work.impl.model.WorkSpec;
import com.google.android.datatransport.TransportScheduleCallback;
import com.google.android.material.textfield.TextInputLayout;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.aead.AeadConfig;
import com.google.crypto.tink.aead.XAesGcmKey;
import com.google.crypto.tink.aead.XAesGcmParameters;
import com.google.crypto.tink.aead.XChaCha20Poly1305Key;
import com.google.crypto.tink.aead.XChaCha20Poly1305KeyManager;
import com.google.crypto.tink.aead.XChaCha20Poly1305Parameters;
import com.google.crypto.tink.aead.internal.XAesGcm;
import com.google.crypto.tink.aead.internal.XAesGcmProtoSerialization;
import com.google.crypto.tink.aead.internal.XChaCha20Poly1305Jce;
import com.google.crypto.tink.aead.internal.XChaCha20Poly1305ProtoSerialization;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Serialization;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.XAesGcmKeyFormat;
import com.google.crypto.tink.proto.XAesGcmParams;
import com.google.crypto.tink.proto.XChaCha20Poly1305KeyFormat;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.streamingaead.internal.LegacyFullStreamingAead;
import com.google.crypto.tink.subtle.XChaCha20Poly1305;
import com.google.crypto.tink.util.SecretBytes;
import java.io.FileNotFoundException;
import java.io.IOException;
import java.security.GeneralSecurityException;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class my1 implements PrimitiveConstructor.PrimitiveConstructionFunction, TextInputLayout.LengthCounter, Interpolator, l, TransportScheduleCallback, Function, ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction, KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction, TinkBugException.ThrowingSupplier {
    public final /* synthetic */ byte a;

    public /* synthetic */ my1(byte b) {
        this.a = b;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static /* synthetic */ void g(int i, int i2) {
        throw new ArrayIndexOutOfBoundsException("Failed writing " + ((char) i) + ((Object) " at index ") + i2);
    }

    public static /* synthetic */ void h(long j) {
        throw new IllegalArgumentException("UTF-8 length does not fit in int: " + j);
    }

    public static /* synthetic */ void i(Object obj, String str) throws GeneralSecurityException {
        throw new GeneralSecurityException(str + obj);
    }

    public static /* synthetic */ void j(Object obj, String str, Object obj2) {
        throw new IllegalArgumentException(str + obj + obj2);
    }

    public static /* synthetic */ void k(String str) {
        throw new IllegalStateException(str);
    }

    public static /* synthetic */ void l(String str, Object obj, Object obj2, Object obj3, Object obj4) {
        throw new IllegalStateException(str + obj + obj2 + obj3 + obj4);
    }

    public static /* synthetic */ void m(Throwable th) {
        throw new RuntimeException(th);
    }

    public static /* synthetic */ void n(Object obj, String str) throws FileNotFoundException {
        throw new FileNotFoundException(str + obj);
    }

    public static /* synthetic */ void o(Object obj, String str) {
        throw new RuntimeException(str + obj);
    }

    public static /* synthetic */ void p(Object obj, String str) throws IOException {
        throw new IOException(str + obj);
    }

    @Override // androidx.transition.l
    public void a(Transition.TransitionListener transitionListener, Transition transition, boolean z) {
        switch (this.a) {
            case 7:
                transitionListener.onTransitionStart(transition, z);
                break;
            case 8:
                transitionListener.onTransitionEnd(transition, z);
                break;
            case 9:
                transitionListener.onTransitionCancel(transition);
                break;
            case 10:
                transitionListener.onTransitionPause(transition);
                break;
            default:
                transitionListener.onTransitionResume(transition);
                break;
        }
    }

    @Override // androidx.arch.core.util.Function
    public Object apply(Object obj) {
        List list = (List) obj;
        WorkSpec.Companion companion = WorkSpec.Companion;
        if (list == null) {
            return null;
        }
        ArrayList arrayList = new ArrayList(wo.z(list, 10));
        Iterator it = list.iterator();
        while (it.hasNext()) {
            arrayList.add(((WorkSpec.WorkInfoPojo) it.next()).toWorkInfo());
        }
        return arrayList;
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) {
        XAesGcmKey xAesGcmKey = (XAesGcmKey) key;
        ParametersSerializer parametersSerializer = XAesGcmProtoSerialization.a;
        return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.XAesGcmKey", com.google.crypto.tink.proto.XAesGcmKey.newBuilder().setKeyValue(ByteString.copyFrom(xAesGcmKey.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).setParams(XAesGcmParams.newBuilder().setSaltSize(xAesGcmKey.getParameters().getSaltSizeBytes()).build()).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, XAesGcmProtoSerialization.a(xAesGcmKey.getParameters().getVariant()), xAesGcmKey.getIdRequirementOrNull());
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor.PrimitiveConstructionFunction
    public Object c(Key key) {
        switch (this.a) {
            case 0:
                return LegacyFullStreamingAead.create((LegacyProtoKey) key);
            case 20:
                return XAesGcm.create((XAesGcmKey) key);
            default:
                XChaCha20Poly1305Key xChaCha20Poly1305Key = (XChaCha20Poly1305Key) key;
                PrimitiveConstructor primitiveConstructor = XChaCha20Poly1305KeyManager.a;
                return XChaCha20Poly1305Jce.isSupported() ? XChaCha20Poly1305Jce.create(xChaCha20Poly1305Key) : XChaCha20Poly1305.create(xChaCha20Poly1305Key);
        }
    }

    @Override // com.google.android.material.textfield.TextInputLayout.LengthCounter
    public int countLength(Editable editable) {
        int i = TextInputLayout.BOX_BACKGROUND_NONE;
        if (editable != null) {
            return editable.length();
        }
        return 0;
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        switch (this.a) {
            case 22:
                ParametersSerializer parametersSerializer = XAesGcmProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.XAesGcmKey")) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to XAesGcmProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    XAesGcmKeyFormat from = XAesGcmKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() == 0) {
                        return XAesGcmParameters.create(XAesGcmProtoSerialization.b(protoParametersSerialization.getKeyTemplate().getOutputPrefixType()), from.getParams().getSaltSize());
                    }
                    p5.j("Only version 0 parameters are accepted");
                    return null;
                } catch (InvalidProtocolBufferException e) {
                    kq0.m("Parsing XAesGcmParameters failed: ", e);
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer2 = XChaCha20Poly1305ProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, AeadConfig.XCHACHA20_POLY1305_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to XChaCha20Poly1305ProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    if (XChaCha20Poly1305KeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry()).getVersion() == 0) {
                        return XChaCha20Poly1305Parameters.create(XChaCha20Poly1305ProtoSerialization.b(protoParametersSerialization.getKeyTemplate().getOutputPrefixType()));
                    }
                    p5.j("Only version 0 parameters are accepted");
                    return null;
                } catch (InvalidProtocolBufferException e2) {
                    kq0.m("Parsing XChaCha20Poly1305Parameters failed: ", e2);
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) {
        switch (this.a) {
            case 21:
                XAesGcmParameters xAesGcmParameters = (XAesGcmParameters) parameters;
                ParametersSerializer parametersSerializer = XAesGcmProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.XAesGcmKey").setValue(XAesGcmKeyFormat.newBuilder().setParams(XAesGcmParams.newBuilder().setSaltSize(xAesGcmParameters.getSaltSizeBytes()).build()).build().toByteString()).setOutputPrefixType(XAesGcmProtoSerialization.a(xAesGcmParameters.getVariant())).build());
            default:
                ParametersSerializer parametersSerializer2 = XChaCha20Poly1305ProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(AeadConfig.XCHACHA20_POLY1305_TYPE_URL).setValue(XChaCha20Poly1305KeyFormat.getDefaultInstance().toByteString()).setOutputPrefixType(XChaCha20Poly1305ProtoSerialization.a(((XChaCha20Poly1305Parameters) parameters).getVariant())).build());
        }
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        ParametersSerializer parametersSerializer = XAesGcmProtoSerialization.a;
        if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.XAesGcmKey")) {
            jj1.h("Wrong type URL in call to XAesGcmProtoSerialization.parseKey");
            return null;
        }
        try {
            com.google.crypto.tink.proto.XAesGcmKey from = com.google.crypto.tink.proto.XAesGcmKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
            if (from.getVersion() != 0) {
                throw new GeneralSecurityException("Only version 0 keys are accepted");
            }
            if (from.getKeyValue().size() == 32) {
                return XAesGcmKey.create(XAesGcmParameters.create(XAesGcmProtoSerialization.b(protoKeySerialization.getOutputPrefixType()), from.getParams().getSaltSize()), SecretBytes.copyFrom(from.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess)), protoKeySerialization.getIdRequirementOrNull());
            }
            throw new GeneralSecurityException("Only 32 byte key size is accepted");
        } catch (InvalidProtocolBufferException unused) {
            p5.j("Parsing XAesGcmKey failed");
            return null;
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 25:
                PrimitiveConstructor primitiveConstructor = XChaCha20Poly1305KeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(XChaCha20Poly1305Parameters.create(XChaCha20Poly1305Parameters.Variant.TINK));
            default:
                PrimitiveConstructor primitiveConstructor2 = XChaCha20Poly1305KeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(XChaCha20Poly1305Parameters.create(XChaCha20Poly1305Parameters.Variant.NO_PREFIX));
        }
    }
}
