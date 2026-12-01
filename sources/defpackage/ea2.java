package defpackage;

import kotlinx.serialization.KSerializer;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.encoding.Decoder;
import kotlinx.serialization.encoding.Encoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ea2 implements KSerializer {
    public static final ea2 INSTANCE = new ea2();
    public static final sd1 a = new sd1("kotlin.uuid.Uuid", od1.INSTANCE);

    @Override // kotlinx.serialization.DeserializationStrategy
    public final Object deserialize(Decoder decoder) {
        decoder.getClass();
        ca2 ca2Var = da2.Companion;
        String strDecodeString = decoder.decodeString();
        ca2Var.getClass();
        strDecodeString.getClass();
        int length = strDecodeString.length();
        da2 da2Var = da2.c;
        int i = 0;
        if (length == 32) {
            long j = 0;
            while (i < 16) {
                long j2 = j << 4;
                char cCharAt = strDecodeString.charAt(i);
                if ((cCharAt >>> '\b') == 0) {
                    long j3 = xh0.b[cCharAt];
                    if (j3 >= 0) {
                        j = j2 | j3;
                        i++;
                    }
                }
                im0.w(i, strDecodeString, "a hexadecimal digit");
                throw null;
            }
            long j4 = 0;
            for (int i2 = 16; i2 < 32; i2++) {
                long j5 = j4 << 4;
                char cCharAt2 = strDecodeString.charAt(i2);
                if ((cCharAt2 >>> '\b') == 0) {
                    long j6 = xh0.b[cCharAt2];
                    if (j6 >= 0) {
                        j4 = j5 | j6;
                    }
                }
                im0.w(i2, strDecodeString, "a hexadecimal digit");
                throw null;
            }
            da2.Companion.getClass();
            return (j == 0 && j4 == 0) ? da2Var : new da2(j, j4);
        }
        if (length != 36) {
            StringBuilder sb = new StringBuilder("Expected either a 36-char string in the standard hex-and-dash UUID format or a 32-char hexadecimal string, but was \"");
            sb.append(strDecodeString.length() <= 64 ? strDecodeString : strDecodeString.substring(0, 64).concat("..."));
            sb.append("\" of length ");
            sb.append(strDecodeString.length());
            throw new IllegalArgumentException(sb.toString());
        }
        long j7 = 0;
        while (i < 8) {
            long j8 = j7 << 4;
            char cCharAt3 = strDecodeString.charAt(i);
            if ((cCharAt3 >>> '\b') == 0) {
                long j9 = xh0.b[cCharAt3];
                if (j9 >= 0) {
                    j7 = j8 | j9;
                    i++;
                }
            }
            im0.w(i, strDecodeString, "a hexadecimal digit");
            throw null;
        }
        if (strDecodeString.charAt(8) != '-') {
            im0.w(8, strDecodeString, "'-' (hyphen)");
            throw null;
        }
        long j10 = 0;
        for (int i3 = 9; i3 < 13; i3++) {
            long j11 = j10 << 4;
            char cCharAt4 = strDecodeString.charAt(i3);
            if ((cCharAt4 >>> '\b') == 0) {
                long j12 = xh0.b[cCharAt4];
                if (j12 >= 0) {
                    j10 = j11 | j12;
                }
            }
            im0.w(i3, strDecodeString, "a hexadecimal digit");
            throw null;
        }
        if (strDecodeString.charAt(13) != '-') {
            im0.w(13, strDecodeString, "'-' (hyphen)");
            throw null;
        }
        long j13 = 0;
        for (int i4 = 14; i4 < 18; i4++) {
            long j14 = j13 << 4;
            char cCharAt5 = strDecodeString.charAt(i4);
            if ((cCharAt5 >>> '\b') == 0) {
                long j15 = xh0.b[cCharAt5];
                if (j15 >= 0) {
                    j13 = j14 | j15;
                }
            }
            im0.w(i4, strDecodeString, "a hexadecimal digit");
            throw null;
        }
        if (strDecodeString.charAt(18) != '-') {
            im0.w(18, strDecodeString, "'-' (hyphen)");
            throw null;
        }
        long j16 = 0;
        for (int i5 = 19; i5 < 23; i5++) {
            long j17 = j16 << 4;
            char cCharAt6 = strDecodeString.charAt(i5);
            if ((cCharAt6 >>> '\b') == 0) {
                long j18 = xh0.b[cCharAt6];
                if (j18 >= 0) {
                    j16 = j17 | j18;
                }
            }
            im0.w(i5, strDecodeString, "a hexadecimal digit");
            throw null;
        }
        if (strDecodeString.charAt(23) != '-') {
            im0.w(23, strDecodeString, "'-' (hyphen)");
            throw null;
        }
        long j19 = 0;
        for (int i6 = 24; i6 < 36; i6++) {
            long j20 = j19 << 4;
            char cCharAt7 = strDecodeString.charAt(i6);
            if ((cCharAt7 >>> '\b') == 0) {
                long j21 = xh0.b[cCharAt7];
                if (j21 >= 0) {
                    j19 = j20 | j21;
                }
            }
            im0.w(i6, strDecodeString, "a hexadecimal digit");
            throw null;
        }
        long j22 = (j7 << 32) | (j10 << 16) | j13;
        long j23 = (j16 << 48) | j19;
        da2.Companion.getClass();
        return (j22 == 0 && j23 == 0) ? da2Var : new da2(j22, j23);
    }

    @Override // kotlinx.serialization.KSerializer, kotlinx.serialization.SerializationStrategy, kotlinx.serialization.DeserializationStrategy
    public final SerialDescriptor getDescriptor() {
        return a;
    }

    @Override // kotlinx.serialization.SerializationStrategy
    public final void serialize(Encoder encoder, Object obj) {
        da2 da2Var = (da2) obj;
        encoder.getClass();
        da2Var.getClass();
        encoder.encodeString(da2Var.toString());
    }
}
