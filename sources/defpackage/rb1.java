package defpackage;

import java.util.Map;
import kotlin.reflect.KClass;
import kotlinx.serialization.KSerializer;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;
import kotlinx.serialization.encoding.Decoder;
import kotlinx.serialization.encoding.Encoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class rb1 implements KSerializer {
    public final /* synthetic */ byte a;
    public final y40 b;
    public final vq0 c;
    public final Object d;

    public rb1(w82 w82Var) {
        this.a = (byte) 1;
        w82Var.getClass();
        this.d = w82Var;
        this.b = y40.INSTANCE;
        this.c = nr2.f(dr0.PUBLICATION, new ob(this, (byte) 9));
    }

    @Override // kotlinx.serialization.DeserializationStrategy
    public final Object deserialize(Decoder decoder) {
        int iDecodeElementIndex;
        byte b = this.a;
        decoder.getClass();
        switch (b) {
            case 0:
                CompositeDecoder compositeDecoderBeginStructure = decoder.beginStructure(getDescriptor());
                if (compositeDecoderBeginStructure.decodeSequentially()) {
                    px2.k(this, compositeDecoderBeginStructure, compositeDecoderBeginStructure.decodeStringElement(getDescriptor(), 0));
                    throw null;
                }
                String strDecodeStringElement = null;
                while (true) {
                    int iDecodeElementIndex2 = compositeDecoderBeginStructure.decodeElementIndex(getDescriptor());
                    if (iDecodeElementIndex2 == -1) {
                        throw new IllegalArgumentException(b2.p("Polymorphic value has not been read for class ", strDecodeStringElement).toString());
                    }
                    if (iDecodeElementIndex2 != 0) {
                        if (iDecodeElementIndex2 == 1) {
                            if (strDecodeStringElement == null) {
                                throw new IllegalArgumentException("Cannot read polymorphic value before its type token");
                            }
                            px2.k(this, compositeDecoderBeginStructure, strDecodeStringElement);
                            throw null;
                        }
                        StringBuilder sb = new StringBuilder("Invalid index in polymorphic deserialization of ");
                        if (strDecodeStringElement == null) {
                            strDecodeStringElement = "unknown class";
                        }
                        sb.append(strDecodeStringElement);
                        sb.append("\n Expected 0, 1 or DECODE_DONE(-1), but found ");
                        sb.append(iDecodeElementIndex2);
                        throw new ql0(sb.toString());
                    }
                    strDecodeStringElement = compositeDecoderBeginStructure.decodeStringElement(getDescriptor(), iDecodeElementIndex2);
                }
                break;
            default:
                SerialDescriptor descriptor = getDescriptor();
                CompositeDecoder compositeDecoderBeginStructure2 = decoder.beginStructure(descriptor);
                if (!compositeDecoderBeginStructure2.decodeSequentially() && (iDecodeElementIndex = compositeDecoderBeginStructure2.decodeElementIndex(getDescriptor())) != -1) {
                    throw new ql0(b2.j(iDecodeElementIndex, "Unexpected index "));
                }
                compositeDecoderBeginStructure2.endStructure(descriptor);
                return this.d;
        }
    }

    @Override // kotlinx.serialization.KSerializer, kotlinx.serialization.SerializationStrategy, kotlinx.serialization.DeserializationStrategy
    public final SerialDescriptor getDescriptor() {
        switch (this.a) {
            case 0:
                break;
        }
        return (SerialDescriptor) this.c.getValue();
    }

    /* JADX WARN: Code duplicated, block: B:18:0x0051  */
    @Override // kotlinx.serialization.SerializationStrategy
    public final void serialize(Encoder encoder, Object obj) {
        KSerializer<?> kSerializer;
        byte b = this.a;
        encoder.getClass();
        obj.getClass();
        switch (b) {
            case 0:
                et1 serializersModule = encoder.getSerializersModule();
                ln lnVar = (ln) this.d;
                zs1 zs1Var = (zs1) serializersModule;
                zs1Var.getClass();
                if (lnVar.isInstance(obj)) {
                    Map<KClass<?>, KSerializer<?>> map = zs1Var.polyBase2Serializers.get(lnVar);
                    kSerializer = map != null ? map.get(pj1.a(obj.getClass())) : null;
                    if (kSerializer == null) {
                        kSerializer = null;
                    }
                    if (kSerializer == null) {
                        kSerializer = null;
                    }
                } else {
                    kSerializer = null;
                }
                if (kSerializer == null) {
                    ln lnVarA = pj1.a(obj.getClass());
                    String simpleName = lnVarA.getSimpleName();
                    if (simpleName == null) {
                        simpleName = String.valueOf(lnVarA);
                    }
                    e03.z(simpleName, lnVar);
                    throw null;
                }
                SerialDescriptor descriptor = getDescriptor();
                CompositeEncoder compositeEncoderBeginStructure = encoder.beginStructure(descriptor);
                compositeEncoderBeginStructure.encodeStringElement(getDescriptor(), 0, kSerializer.getDescriptor().getSerialName());
                compositeEncoderBeginStructure.encodeSerializableElement(getDescriptor(), 1, kSerializer, obj);
                compositeEncoderBeginStructure.endStructure(descriptor);
                return;
            default:
                encoder.beginStructure(getDescriptor()).endStructure(getDescriptor());
                return;
        }
    }

    public String toString() {
        switch (this.a) {
            case 0:
                return "kotlinx.serialization.PolymorphicSerializer(baseClass: " + ((ln) this.d) + ')';
            default:
                return super.toString();
        }
    }

    public rb1(ln lnVar) {
        this.a = (byte) 0;
        this.d = lnVar;
        this.b = y40.INSTANCE;
        this.c = nr2.f(dr0.PUBLICATION, new ob(this, (byte) 12));
    }
}
