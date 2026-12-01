package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import android.text.InputFilter;
import android.text.method.TransformationMethod;
import java.util.Arrays;
import kotlinx.serialization.SerializationStrategy;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.descriptors.SerialKind;
import kotlinx.serialization.encoding.CompositeEncoder;
import kotlinx.serialization.encoding.Encoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class pw2 implements Encoder, CompositeEncoder {
    public static final int[] a;
    public static final int[][] b;
    public static int[][] c;
    public static int[][] d;
    public static int[][] e;
    public static int[][] f;

    static {
        int[] iArr = new int[0];
        a = iArr;
        b = new int[][]{iArr};
    }

    public static ih a(int i, int i2, ch chVar) {
        if ((i2 & 2) != 0) {
            chVar = ch.SUSPEND;
        }
        if (i == -2) {
            if (chVar != ch.SUSPEND) {
                return new sq(1, chVar);
            }
            el.Factory.getClass();
            return new ih(dl.b);
        }
        if (i == -1) {
            if (chVar == ch.SUSPEND) {
                return new sq(1, ch.DROP_OLDEST);
            }
            jj1.h("CONFLATED capacity cannot be used with non-default onBufferOverflow");
            return null;
        }
        if (i == 0) {
            return chVar == ch.SUSPEND ? new ih(0) : new sq(1, chVar);
        }
        if (i != Integer.MAX_VALUE) {
            return chVar == ch.SUSPEND ? new ih(i) : new sq(i, chVar);
        }
        return new ih(Integer.MAX_VALUE);
    }

    public static final int e(SerialDescriptor serialDescriptor, SerialDescriptor[] serialDescriptorArr) {
        serialDescriptorArr.getClass();
        int iHashCode = (serialDescriptor.getSerialName().hashCode() * 31) + Arrays.hashCode(serialDescriptorArr);
        v vVar = new v(serialDescriptor);
        int iHashCode2 = 1;
        int i = 1;
        while (true) {
            int iHashCode3 = 0;
            if (!vVar.hasNext()) {
                break;
            }
            int i2 = i * 31;
            String serialName = ((SerialDescriptor) vVar.next()).getSerialName();
            if (serialName != null) {
                iHashCode3 = serialName.hashCode();
            }
            i = i2 + iHashCode3;
        }
        v vVar2 = new v(serialDescriptor);
        while (vVar2.hasNext()) {
            int i3 = iHashCode2 * 31;
            SerialKind kind = ((SerialDescriptor) vVar2.next()).getKind();
            iHashCode2 = i3 + (kind != null ? kind.hashCode() : 0);
        }
        return (((iHashCode * 31) + i) * 31) + iHashCode2;
    }

    public static final void g(String str) {
        str.getClass();
        throw new IllegalArgumentException(b2.q("No valid saved state was found for the key '", str, "'. It may be missing, null, or not of the expected type. This can occur if the value was saved with a different type or if the saved state was modified unexpectedly."));
    }

    public static Object h(Parcel parcel, Parcelable.Creator creator) {
        if (parcel.readInt() != 0) {
            return creator.createFromParcel(parcel);
        }
        return null;
    }

    public static final void i(Object[] objArr, int i, int i2) {
        objArr.getClass();
        while (i < i2) {
            objArr[i] = null;
            i++;
        }
    }

    public static final String l(Object[] objArr, int i, int i2, z zVar) {
        StringBuilder sb = new StringBuilder((i2 * 3) + 2);
        sb.append("[");
        for (int i3 = 0; i3 < i2; i3++) {
            if (i3 > 0) {
                sb.append(", ");
            }
            Object obj = objArr[i + i3];
            if (obj == zVar) {
                sb.append("(this Collection)");
            } else {
                sb.append(obj);
            }
        }
        sb.append("]");
        return sb.toString();
    }

    /* JADX WARN: Code duplicated, block: B:36:0x0072 A[PHI: r16
  0x0072: PHI (r16v3 long) = (r16v2 long), (r16v5 long) binds: [B:30:0x0065, B:34:0x006f] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:39:0x007e A[LOOP:0: B:25:0x0054->B:39:0x007e, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:58:0x0092 A[EDGE_INSN: B:58:0x0092->B:43:0x0092 BREAK  A[LOOP:0: B:25:0x0054->B:39:0x007e], SYNTHETIC] */
    public static final long m(String str, long j, long j2, long j3) {
        String property;
        boolean z;
        long j4;
        int i;
        long j5;
        int i2 = o02.a;
        Long lValueOf = null;
        try {
            property = System.getProperty(str);
        } catch (SecurityException unused) {
            property = null;
        }
        if (property == null) {
            return j;
        }
        int i3 = 10;
        px2.e(10);
        int length = property.length();
        if (length != 0) {
            int i4 = 0;
            char cCharAt = property.charAt(0);
            long j6 = -9223372036854775807L;
            if (cCharAt < '0') {
                z = true;
                if (length != 1) {
                    if (cCharAt == '+') {
                        z = false;
                        i4 = 1;
                    } else if (cCharAt == '-') {
                        j6 = Long.MIN_VALUE;
                        i4 = 1;
                    }
                }
            } else {
                z = false;
            }
            long j7 = 0;
            long j8 = -256204778801521550L;
            while (true) {
                if (i4 >= length) {
                    if (!z) {
                        lValueOf = Long.valueOf(-j7);
                        break;
                    }
                    lValueOf = Long.valueOf(j7);
                    break;
                }
                int iDigit = Character.digit((int) property.charAt(i4), i3);
                if (iDigit < 0) {
                    break;
                }
                if (j7 < j8) {
                    if (j8 != -256204778801521550L) {
                        break;
                    }
                    j8 = j6 / 10;
                    if (j7 < j8) {
                        break;
                    }
                    j4 = j7 * 10;
                    i = length;
                    j5 = iDigit;
                    if (j4 < j6 + j5) {
                        break;
                        break;
                    }
                    j7 = j4 - j5;
                    i4++;
                    length = i;
                    i3 = 10;
                } else {
                    j4 = j7 * 10;
                    i = length;
                    j5 = iDigit;
                    if (j4 < j6 + j5) {
                        break;
                    }
                    j7 = j4 - j5;
                    i4++;
                    length = i;
                    i3 = 10;
                }
            }
        }
        if (lValueOf == null) {
            throw new IllegalStateException(("System property '" + str + "' has unrecognized value '" + property + '\'').toString());
        }
        long jLongValue = lValueOf.longValue();
        if (j2 <= jLongValue && jLongValue <= j3) {
            return jLongValue;
        }
        throw new IllegalStateException(("System property '" + str + "' should be in range " + j2 + ".." + j3 + ", but is '" + jLongValue + '\'').toString());
    }

    public static int n(int i, int i2, String str) {
        return (int) m(str, i, 1L, (i2 & 8) != 0 ? Integer.MAX_VALUE : ot.MAX_SUPPORTED_POOL_SIZE);
    }

    public static final String o(SerialDescriptor serialDescriptor) {
        return uo.L(wm3.l(0, serialDescriptor.getElementsCount()), ", ", serialDescriptor.getSerialName() + '(', ")", new i(serialDescriptor, (byte) 6), 24);
    }

    public static void r(Parcel parcel, Parcelable parcelable) {
        if (parcelable == null) {
            parcel.writeInt(0);
        } else {
            parcel.writeInt(1);
            parcelable.writeToParcel(parcel, 0);
        }
    }

    public static void t(int i, Object[] objArr) {
        for (int i2 = 0; i2 < i; i2++) {
            if (objArr[i2] == null) {
                StringBuilder sb = new StringBuilder(String.valueOf(i2).length() + 9);
                sb.append("at index ");
                sb.append(i2);
                throw new NullPointerException(sb.toString());
            }
        }
    }

    public static boolean x(byte b2) {
        return b2 > -65;
    }

    public boolean A(p13 p13Var, m13 m13Var, m13 m13Var2) {
        return e03.J(j13.i, p13Var, m13Var, m13Var2);
    }

    public abstract void b(SerialDescriptor serialDescriptor, int i);

    @Override // kotlinx.serialization.encoding.Encoder
    public CompositeEncoder beginCollection(SerialDescriptor serialDescriptor, int i) {
        serialDescriptor.getClass();
        return this;
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public CompositeEncoder beginStructure(SerialDescriptor serialDescriptor) {
        serialDescriptor.getClass();
        return this;
    }

    public abstract void c(Object obj);

    public abstract InputFilter[] d(InputFilter[] inputFilterArr);

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeBoolean(boolean z) {
        c(Boolean.valueOf(z));
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeBooleanElement(SerialDescriptor serialDescriptor, int i, boolean z) {
        serialDescriptor.getClass();
        b(serialDescriptor, i);
        encodeBoolean(z);
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeByte(byte b2) {
        c(Byte.valueOf(b2));
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeByteElement(SerialDescriptor serialDescriptor, int i, byte b2) {
        serialDescriptor.getClass();
        b(serialDescriptor, i);
        encodeByte(b2);
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeChar(char c2) {
        c(Character.valueOf(c2));
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeCharElement(SerialDescriptor serialDescriptor, int i, char c2) {
        serialDescriptor.getClass();
        b(serialDescriptor, i);
        encodeChar(c2);
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeDouble(double d2) {
        c(Double.valueOf(d2));
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeDoubleElement(SerialDescriptor serialDescriptor, int i, double d2) {
        serialDescriptor.getClass();
        b(serialDescriptor, i);
        encodeDouble(d2);
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeEnum(SerialDescriptor serialDescriptor, int i) {
        serialDescriptor.getClass();
        c(Integer.valueOf(i));
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeFloat(float f2) {
        c(Float.valueOf(f2));
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeFloatElement(SerialDescriptor serialDescriptor, int i, float f2) {
        serialDescriptor.getClass();
        b(serialDescriptor, i);
        encodeFloat(f2);
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public abstract Encoder encodeInline(SerialDescriptor serialDescriptor);

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public Encoder encodeInlineElement(SerialDescriptor serialDescriptor, int i) {
        serialDescriptor.getClass();
        b(serialDescriptor, i);
        return encodeInline(serialDescriptor.getElementDescriptor(i));
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeInt(int i) {
        c(Integer.valueOf(i));
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeIntElement(SerialDescriptor serialDescriptor, int i, int i2) {
        serialDescriptor.getClass();
        b(serialDescriptor, i);
        encodeInt(i2);
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeLong(long j) {
        c(Long.valueOf(j));
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeLongElement(SerialDescriptor serialDescriptor, int i, long j) {
        serialDescriptor.getClass();
        b(serialDescriptor, i);
        encodeLong(j);
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeNullableSerializableElement(SerialDescriptor serialDescriptor, int i, SerializationStrategy serializationStrategy, Object obj) {
        serialDescriptor.getClass();
        serializationStrategy.getClass();
        b(serialDescriptor, i);
        encodeNullableSerializableValue(serializationStrategy, obj);
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeNullableSerializableValue(SerializationStrategy serializationStrategy, Object obj) {
        serializationStrategy.getClass();
        if (serializationStrategy.getDescriptor().isNullable()) {
            encodeSerializableValue(serializationStrategy, obj);
        } else if (obj == null) {
            encodeNull();
        } else {
            encodeSerializableValue(serializationStrategy, obj);
        }
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeSerializableElement(SerialDescriptor serialDescriptor, int i, SerializationStrategy serializationStrategy, Object obj) {
        serialDescriptor.getClass();
        serializationStrategy.getClass();
        b(serialDescriptor, i);
        encodeSerializableValue(serializationStrategy, obj);
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public abstract void encodeSerializableValue(SerializationStrategy serializationStrategy, Object obj);

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeShort(short s) {
        c(Short.valueOf(s));
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeShortElement(SerialDescriptor serialDescriptor, int i, short s) {
        serialDescriptor.getClass();
        b(serialDescriptor, i);
        encodeShort(s);
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeString(String str) {
        str.getClass();
        c(str);
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void encodeStringElement(SerialDescriptor serialDescriptor, int i, String str) {
        serialDescriptor.getClass();
        str.getClass();
        b(serialDescriptor, i);
        encodeString(str);
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public void endStructure(SerialDescriptor serialDescriptor) {
        serialDescriptor.getClass();
    }

    public abstract boolean f();

    public abstract void j(boolean z);

    public abstract void k(boolean z);

    public abstract void p();

    public abstract TransformationMethod q(TransformationMethod transformationMethod);

    public e13 s(r43 r43Var) {
        return (e13) j13.j.getAndSet(r43Var, e13.d);
    }

    @Override // kotlinx.serialization.encoding.CompositeEncoder
    public boolean shouldEncodeElementDefault(SerialDescriptor serialDescriptor, int i) {
        serialDescriptor.getClass();
        return true;
    }

    public m13 u(r43 r43Var) {
        return (m13) j13.i.getAndSet(r43Var, m13.c);
    }

    public void v(m13 m13Var, m13 m13Var2) {
        j13.h.lazySet(m13Var, m13Var2);
    }

    public void w(m13 m13Var, Thread thread) {
        j13.g.lazySet(m13Var, thread);
    }

    public boolean y(r43 r43Var, e13 e13Var, e13 e13Var2) {
        return e03.J(j13.j, r43Var, e13Var, e13Var2);
    }

    public boolean z(p13 p13Var, Object obj, Object obj2) {
        return e03.J(j13.k, p13Var, obj, obj2);
    }

    @Override // kotlinx.serialization.encoding.Encoder
    public void encodeNotNullMark() {
    }
}
