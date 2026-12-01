package defpackage;

import java.util.Arrays;
import kotlinx.serialization.KSerializer;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.encoding.Decoder;
import kotlinx.serialization.encoding.Encoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h60 implements KSerializer {
    public final Enum[] a;
    public final j02 b;

    public h60(String str, Enum[] enumArr) {
        this.a = enumArr;
        this.b = new j02(new he(this, str, (byte) 2));
    }

    @Override // kotlinx.serialization.DeserializationStrategy
    public final Object deserialize(Decoder decoder) {
        decoder.getClass();
        int iDecodeEnum = decoder.decodeEnum(getDescriptor());
        Enum[] enumArr = this.a;
        if (iDecodeEnum >= 0 && iDecodeEnum < enumArr.length) {
            return enumArr[iDecodeEnum];
        }
        throw new ql0(iDecodeEnum + " is not among valid " + getDescriptor().getSerialName() + " enum values, values size is " + enumArr.length);
    }

    @Override // kotlinx.serialization.KSerializer, kotlinx.serialization.SerializationStrategy, kotlinx.serialization.DeserializationStrategy
    public final SerialDescriptor getDescriptor() {
        return (SerialDescriptor) this.b.getValue();
    }

    @Override // kotlinx.serialization.SerializationStrategy
    public final void serialize(Encoder encoder, Object obj) {
        Enum r5 = (Enum) obj;
        encoder.getClass();
        r5.getClass();
        Enum[] enumArr = this.a;
        int iG = nb.G(enumArr, r5);
        if (iG != -1) {
            encoder.encodeEnum(getDescriptor(), iG);
            return;
        }
        StringBuilder sb = new StringBuilder();
        sb.append(r5);
        String serialName = getDescriptor().getSerialName();
        String string = Arrays.toString(enumArr);
        string.getClass();
        sb.append(" is not a valid enum ");
        sb.append(serialName);
        sb.append(", must be one of ");
        sb.append(string);
        throw new ql0(sb.toString());
    }

    public final String toString() {
        return "kotlinx.serialization.internal.EnumSerializer<" + getDescriptor().getSerialName() + '>';
    }
}
