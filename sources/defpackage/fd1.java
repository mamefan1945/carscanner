package defpackage;

import kotlinx.serialization.KSerializer;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;
import kotlinx.serialization.encoding.Decoder;
import kotlinx.serialization.encoding.Encoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class fd1 implements KSerializer {
    public final KSerializer a;
    public final ed1 b;

    public fd1(KSerializer kSerializer) {
        kSerializer.getClass();
        this.a = kSerializer;
        this.b = new ed1(kSerializer.getDescriptor());
    }

    public int a(Object obj) {
        boolean[] zArr = (boolean[]) obj;
        zArr.getClass();
        return zArr.length;
    }

    public Object b() {
        return new boolean[0];
    }

    public void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        yf yfVar = (yf) obj;
        yfVar.getClass();
        boolean zDecodeBooleanElement = compositeDecoder.decodeBooleanElement(this.b, i);
        yfVar.l(yfVar.o() + 1);
        boolean[] zArr = yfVar.c;
        int i2 = yfVar.d;
        yfVar.d = i2 + 1;
        zArr[i2] = zDecodeBooleanElement;
    }

    public Object d(Object obj) {
        boolean[] zArr = (boolean[]) obj;
        zArr.getClass();
        yf yfVar = new yf();
        yfVar.c = zArr;
        yfVar.d = zArr.length;
        yfVar.l(10);
        return yfVar;
    }

    @Override // kotlinx.serialization.DeserializationStrategy
    public final Object deserialize(Decoder decoder) {
        decoder.getClass();
        b43 b43Var = (b43) d(b());
        int iO = b43Var.o();
        SerialDescriptor serialDescriptor = this.b;
        CompositeDecoder compositeDecoderBeginStructure = decoder.beginStructure(serialDescriptor);
        if (!compositeDecoderBeginStructure.decodeSequentially()) {
            while (true) {
                int iDecodeElementIndex = compositeDecoderBeginStructure.decodeElementIndex(serialDescriptor);
                if (iDecodeElementIndex == -1) {
                    break;
                }
                c(compositeDecoderBeginStructure, iDecodeElementIndex + iO, b43Var);
            }
        } else {
            int iDecodeCollectionSize = compositeDecoderBeginStructure.decodeCollectionSize(serialDescriptor);
            b43Var.l(iDecodeCollectionSize);
            if (iDecodeCollectionSize < 0) {
                jj1.h("Size must be known in advance when using READ_ALL");
                return null;
            }
            for (int i = 0; i < iDecodeCollectionSize; i++) {
                c(compositeDecoderBeginStructure, iO + i, b43Var);
            }
        }
        compositeDecoderBeginStructure.endStructure(serialDescriptor);
        return b43Var.b();
    }

    public void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        boolean[] zArr = (boolean[]) obj;
        compositeEncoder.getClass();
        zArr.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeBooleanElement(this.b, i2, zArr[i2]);
        }
    }

    @Override // kotlinx.serialization.KSerializer, kotlinx.serialization.SerializationStrategy, kotlinx.serialization.DeserializationStrategy
    public final SerialDescriptor getDescriptor() {
        return this.b;
    }

    @Override // kotlinx.serialization.SerializationStrategy
    public final void serialize(Encoder encoder, Object obj) {
        encoder.getClass();
        int iA = a(obj);
        ed1 ed1Var = this.b;
        CompositeEncoder compositeEncoderBeginCollection = encoder.beginCollection(ed1Var, iA);
        e(compositeEncoderBeginCollection, obj, iA);
        compositeEncoderBeginCollection.endStructure(ed1Var);
    }
}
