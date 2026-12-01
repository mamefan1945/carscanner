package androidx.emoji2.text.flatbuffer;

import defpackage.b2;
import defpackage.k82;
import defpackage.o90;
import defpackage.p90;
import defpackage.r72;
import defpackage.zi1;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class FlexBuffers {
    public static final int FBT_BLOB = 25;
    public static final int FBT_BOOL = 26;
    public static final int FBT_FLOAT = 3;
    public static final int FBT_INDIRECT_FLOAT = 8;
    public static final int FBT_INDIRECT_INT = 6;
    public static final int FBT_INDIRECT_UINT = 7;
    public static final int FBT_INT = 1;
    public static final int FBT_KEY = 4;
    public static final int FBT_MAP = 9;
    public static final int FBT_NULL = 0;
    public static final int FBT_STRING = 5;
    public static final int FBT_UINT = 2;
    public static final int FBT_VECTOR = 10;
    public static final int FBT_VECTOR_BOOL = 36;
    public static final int FBT_VECTOR_FLOAT = 13;
    public static final int FBT_VECTOR_FLOAT2 = 18;
    public static final int FBT_VECTOR_FLOAT3 = 21;
    public static final int FBT_VECTOR_FLOAT4 = 24;
    public static final int FBT_VECTOR_INT = 11;
    public static final int FBT_VECTOR_INT2 = 16;
    public static final int FBT_VECTOR_INT3 = 19;
    public static final int FBT_VECTOR_INT4 = 22;
    public static final int FBT_VECTOR_KEY = 14;
    public static final int FBT_VECTOR_STRING_DEPRECATED = 15;
    public static final int FBT_VECTOR_UINT = 12;
    public static final int FBT_VECTOR_UINT2 = 17;
    public static final int FBT_VECTOR_UINT3 = 20;
    public static final int FBT_VECTOR_UINT4 = 23;
    public static final ArrayReadWriteBuf a = new ArrayReadWriteBuf(new byte[]{0}, 1);

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class FlexBufferException extends RuntimeException {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class KeyVector {
        public final c a;

        public KeyVector(c cVar) {
            this.a = cVar;
        }

        public int size() {
            return this.a.size;
        }

        public final String toString() {
            StringBuilder sb = new StringBuilder();
            sb.append('[');
            int i = 0;
            while (true) {
                c cVar = this.a;
                if (i >= cVar.size) {
                    sb.append("]");
                    return sb.toString();
                }
                cVar.b(i).b(sb);
                if (i != cVar.size - 1) {
                    sb.append(", ");
                }
                i++;
            }
        }
    }

    public static int a(zi1 zi1Var, int i, int i2) {
        return (int) (((long) i) - d(zi1Var, i, i2));
    }

    public static double b(zi1 zi1Var, int i, int i2) {
        if (i2 == 4) {
            return zi1Var.getFloat(i);
        }
        if (i2 != 8) {
            return -1.0d;
        }
        return zi1Var.getDouble(i);
    }

    public static long c(zi1 zi1Var, int i, int i2) {
        int i3;
        if (i2 == 1) {
            i3 = zi1Var.get(i);
        } else if (i2 == 2) {
            i3 = zi1Var.getShort(i);
        } else {
            if (i2 != 4) {
                if (i2 != 8) {
                    return -1L;
                }
                return zi1Var.getLong(i);
            }
            i3 = zi1Var.getInt(i);
        }
        return i3;
    }

    public static long d(zi1 zi1Var, int i, int i2) {
        if (i2 == 1) {
            return zi1Var.get(i) & r72.MAX_VALUE;
        }
        if (i2 == 2) {
            return zi1Var.getShort(i) & k82.MAX_VALUE;
        }
        if (i2 == 4) {
            return ((long) zi1Var.getInt(i)) & 4294967295L;
        }
        if (i2 != 8) {
            return -1L;
        }
        return zi1Var.getLong(i);
    }

    public static int e(int i, int i2) {
        if (i2 == 0) {
            return i + 10;
        }
        if (i2 == 2) {
            return i + 15;
        }
        if (i2 == 3) {
            return i + 18;
        }
        if (i2 != 4) {
            return 0;
        }
        return i + 21;
    }

    @Deprecated
    public static Reference getRoot(ByteBuffer byteBuffer) {
        return getRoot(byteBuffer.hasArray() ? new ArrayReadWriteBuf(byteBuffer.array(), byteBuffer.limit()) : new ByteBufferReadWriteBuf(byteBuffer));
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Reference {
        public static final Reference f = new Reference(FlexBuffers.a, 0, 1, 0);
        public final zi1 a;
        public final int b;
        public final int c;
        public final int d;
        public final int e;

        public Reference(zi1 zi1Var, int i, int i2, int i3) {
            this(zi1Var, i, i2, 1 << (i3 & 3), i3 >> 2);
        }

        public final d a() {
            boolean zIsVector = isVector();
            int i = this.d;
            int i2 = this.c;
            int i3 = this.b;
            zi1 zi1Var = this.a;
            if (zIsVector) {
                return new d(zi1Var, FlexBuffers.a(zi1Var, i3, i2), i);
            }
            int i4 = this.e;
            if (i4 == 15) {
                return new c(zi1Var, FlexBuffers.a(zi1Var, i3, i2), i, 4);
            }
            return ((i4 < 11 || i4 > 15) && i4 != 36) ? d.d : new c(zi1Var, FlexBuffers.a(zi1Var, i3, i2), i, i4 - 10);
        }

        public boolean asBoolean() {
            if (isBoolean()) {
                return this.a.get(this.b) != 0;
            }
            return asUInt() != 0;
        }

        public double asFloat() {
            int i = this.c;
            int i2 = this.b;
            zi1 zi1Var = this.a;
            int i3 = this.e;
            if (i3 == 3) {
                return FlexBuffers.b(zi1Var, i2, i);
            }
            if (i3 == 1) {
                return (int) FlexBuffers.c(zi1Var, i2, i);
            }
            if (i3 != 2) {
                if (i3 == 5) {
                    return Double.parseDouble(asString());
                }
                int i4 = this.d;
                if (i3 == 6) {
                    return (int) FlexBuffers.c(zi1Var, FlexBuffers.a(zi1Var, i2, i), i4);
                }
                if (i3 == 7) {
                    return FlexBuffers.d(zi1Var, FlexBuffers.a(zi1Var, i2, i), i4);
                }
                if (i3 == 8) {
                    return FlexBuffers.b(zi1Var, FlexBuffers.a(zi1Var, i2, i), i4);
                }
                if (i3 == 10) {
                    return a().size;
                }
                if (i3 != 26) {
                    return 0.0d;
                }
            }
            return FlexBuffers.d(zi1Var, i2, i);
        }

        public int asInt() {
            int i = this.b;
            zi1 zi1Var = this.a;
            int i2 = this.c;
            int i3 = this.e;
            if (i3 == 1) {
                return (int) FlexBuffers.c(zi1Var, i, i2);
            }
            if (i3 == 2) {
                return (int) FlexBuffers.d(zi1Var, i, i2);
            }
            if (i3 == 3) {
                return (int) FlexBuffers.b(zi1Var, i, i2);
            }
            if (i3 == 5) {
                return Integer.parseInt(asString());
            }
            int i4 = this.d;
            if (i3 == 6) {
                return (int) FlexBuffers.c(zi1Var, FlexBuffers.a(zi1Var, i, i2), i4);
            }
            if (i3 == 7) {
                return (int) FlexBuffers.d(zi1Var, FlexBuffers.a(zi1Var, i, i2), i2);
            }
            if (i3 == 8) {
                return (int) FlexBuffers.b(zi1Var, FlexBuffers.a(zi1Var, i, i2), i4);
            }
            if (i3 == 10) {
                return a().size;
            }
            if (i3 != 26) {
                return 0;
            }
            return (int) FlexBuffers.c(zi1Var, i, i2);
        }

        public long asLong() {
            int i = this.b;
            zi1 zi1Var = this.a;
            int i2 = this.c;
            int i3 = this.e;
            if (i3 == 1) {
                return FlexBuffers.c(zi1Var, i, i2);
            }
            if (i3 == 2) {
                return FlexBuffers.d(zi1Var, i, i2);
            }
            if (i3 == 3) {
                return (long) FlexBuffers.b(zi1Var, i, i2);
            }
            if (i3 == 5) {
                try {
                    return Long.parseLong(asString());
                } catch (NumberFormatException unused) {
                    return 0L;
                }
            }
            int i4 = this.d;
            if (i3 == 6) {
                return FlexBuffers.c(zi1Var, FlexBuffers.a(zi1Var, i, i2), i4);
            }
            if (i3 == 7) {
                return FlexBuffers.d(zi1Var, FlexBuffers.a(zi1Var, i, i2), i2);
            }
            if (i3 == 8) {
                return (long) FlexBuffers.b(zi1Var, FlexBuffers.a(zi1Var, i, i2), i4);
            }
            if (i3 == 10) {
                return a().size;
            }
            if (i3 != 26) {
                return 0L;
            }
            return (int) FlexBuffers.c(zi1Var, i, i2);
        }

        public String asString() {
            boolean zIsString = isString();
            int i = this.d;
            int i2 = this.b;
            zi1 zi1Var = this.a;
            if (zIsString) {
                int iA = FlexBuffers.a(zi1Var, i2, this.c);
                return zi1Var.getString(iA, (int) FlexBuffers.d(zi1Var, iA - i, i));
            }
            if (!isKey()) {
                return "";
            }
            int iA2 = FlexBuffers.a(zi1Var, i2, i);
            int i3 = iA2;
            while (zi1Var.get(i3) != 0) {
                i3++;
            }
            return zi1Var.getString(iA2, i3 - iA2);
        }

        public long asUInt() {
            int i = this.b;
            zi1 zi1Var = this.a;
            int i2 = this.c;
            int i3 = this.e;
            if (i3 == 2) {
                return FlexBuffers.d(zi1Var, i, i2);
            }
            if (i3 == 1) {
                return FlexBuffers.c(zi1Var, i, i2);
            }
            if (i3 == 3) {
                return (long) FlexBuffers.b(zi1Var, i, i2);
            }
            if (i3 == 10) {
                return a().size;
            }
            if (i3 == 26) {
                return (int) FlexBuffers.c(zi1Var, i, i2);
            }
            if (i3 == 5) {
                return Long.parseLong(asString());
            }
            int i4 = this.d;
            if (i3 == 6) {
                return FlexBuffers.c(zi1Var, FlexBuffers.a(zi1Var, i, i2), i4);
            }
            if (i3 == 7) {
                return FlexBuffers.d(zi1Var, FlexBuffers.a(zi1Var, i, i2), i4);
            }
            if (i3 != 8) {
                return 0L;
            }
            return (long) FlexBuffers.b(zi1Var, FlexBuffers.a(zi1Var, i, i2), i2);
        }

        public final StringBuilder b(StringBuilder sb) {
            int i = this.e;
            if (i != 36) {
                int i2 = this.d;
                int i3 = this.c;
                int i4 = this.b;
                zi1 zi1Var = this.a;
                switch (i) {
                    case 0:
                        sb.append("null");
                        return sb;
                    case 1:
                    case 6:
                        sb.append(asLong());
                        return sb;
                    case 2:
                    case 7:
                        sb.append(asUInt());
                        return sb;
                    case 3:
                    case 8:
                        sb.append(asFloat());
                        return sb;
                    case 4:
                        p90 p90Var = isKey() ? new p90(zi1Var, FlexBuffers.a(zi1Var, i4, i3), i2) : p90.d;
                        sb.append('\"');
                        p90Var.a(sb);
                        sb.append('\"');
                        return sb;
                    case 5:
                        sb.append('\"');
                        sb.append(asString());
                        sb.append('\"');
                        return sb;
                    case 9:
                        (isMap() ? new a(zi1Var, FlexBuffers.a(zi1Var, i4, i3), i2) : a.e).a(sb);
                        return sb;
                    case 10:
                        a().a(sb);
                        return sb;
                    case 11:
                    case 12:
                    case 13:
                    case 14:
                    case 15:
                        break;
                    case 16:
                    case 17:
                    case 18:
                    case 19:
                    case 20:
                    case 21:
                    case 22:
                    case 23:
                    case 24:
                        throw new FlexBufferException(b2.j(i, "not_implemented:"));
                    case 25:
                        ((isBlob() || isString()) ? new o90(zi1Var, FlexBuffers.a(zi1Var, i4, i3), i2) : o90.d).a(sb);
                        return sb;
                    case 26:
                        sb.append(asBoolean());
                        return sb;
                    default:
                        return sb;
                }
            }
            sb.append(a());
            return sb;
        }

        public int getType() {
            return this.e;
        }

        public boolean isBlob() {
            return this.e == 25;
        }

        public boolean isBoolean() {
            return this.e == 26;
        }

        public boolean isFloat() {
            int i = this.e;
            return i == 3 || i == 8;
        }

        public boolean isInt() {
            int i = this.e;
            return i == 1 || i == 6;
        }

        public boolean isIntOrUInt() {
            return isInt() || isUInt();
        }

        public boolean isKey() {
            return this.e == 4;
        }

        public boolean isMap() {
            return this.e == 9;
        }

        public boolean isNull() {
            return this.e == 0;
        }

        public boolean isNumeric() {
            return isIntOrUInt() || isFloat();
        }

        public boolean isString() {
            return this.e == 5;
        }

        public boolean isTypedVector() {
            int i = this.e;
            return (i >= 11 && i <= 15) || i == 36;
        }

        public boolean isUInt() {
            int i = this.e;
            return i == 2 || i == 7;
        }

        public boolean isVector() {
            int i = this.e;
            return i == 10 || i == 9;
        }

        public final String toString() {
            StringBuilder sb = new StringBuilder(128);
            b(sb);
            return sb.toString();
        }

        public Reference(zi1 zi1Var, int i, int i2, int i3, int i4) {
            this.a = zi1Var;
            this.b = i;
            this.c = i2;
            this.d = i3;
            this.e = i4;
        }
    }

    public static Reference getRoot(zi1 zi1Var) {
        int iLimit = zi1Var.limit();
        byte b = zi1Var.get(iLimit - 1);
        int i = iLimit - 2;
        return new Reference(zi1Var, i - b, b, zi1Var.get(i) & r72.MAX_VALUE);
    }
}
