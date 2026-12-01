package defpackage;

import kotlinx.serialization.KSerializer;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.encoding.Decoder;
import kotlinx.serialization.encoding.Encoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ul0 implements KSerializer {
    public static final ul0 INSTANCE = new ul0();
    public static final sd1 a = new sd1("kotlin.time.Instant", od1.INSTANCE);

    /* JADX WARN: Code duplicated, block: B:193:0x046e  */
    /* JADX WARN: Code duplicated, block: B:194:0x0491  */
    /* JADX WARN: Instruction removed from duplicated block: B:193:0x046e, please report this as an issue */
    /* JADX WARN: Instruction removed from duplicated block: B:194:0x0491, please report this as an issue */
    @Override // kotlinx.serialization.DeserializationStrategy
    public final Object deserialize(Decoder decoder) {
        int i;
        tl0 tl0VarB;
        int i2;
        int i3;
        int i4;
        char cCharAt;
        char cCharAt2;
        decoder.getClass();
        nl0 nl0Var = ol0.Companion;
        String strDecodeString = decoder.decodeString();
        nl0Var.getClass();
        strDecodeString.getClass();
        if (strDecodeString.length() == 0) {
            tl0VarB = new g9("An empty string is not a valid Instant", strDecodeString, (byte) 13);
        } else {
            char cCharAt3 = strDecodeString.charAt(0);
            if (cCharAt3 == '+' || cCharAt3 == '-') {
                i = 1;
            } else {
                i = 0;
                cCharAt3 = ' ';
            }
            int iCharAt = 0;
            int i5 = i;
            while (i5 < strDecodeString.length() && '0' <= (cCharAt2 = strDecodeString.charAt(i5)) && cCharAt2 < ':') {
                iCharAt = (iCharAt * 10) + (strDecodeString.charAt(i5) - '0');
                i5++;
            }
            int i6 = i5 - i;
            if (i6 > 10) {
                tl0VarB = rl0.c(strDecodeString, "Expected at most 10 digits for the year number, got " + i6 + " digits");
            } else if (i6 == 10 && strDecodeString.charAt(i) >= '2') {
                tl0VarB = rl0.c(strDecodeString, "Expected at most 9 digits for the year number or year 1000000000, got " + i6 + " digits");
            } else if (i6 < 4) {
                tl0VarB = rl0.c(strDecodeString, "The year number must be padded to 4 digits, got " + i6 + " digits");
            } else if (cCharAt3 == '+' && i6 == 4) {
                tl0VarB = rl0.c(strDecodeString, "The '+' sign at the start is only valid for year numbers longer than 4 digits");
            } else if (cCharAt3 != ' ' || i6 == 4) {
                if (cCharAt3 == '-') {
                    iCharAt = -iCharAt;
                }
                int i7 = i5 + 16;
                if (strDecodeString.length() < i7) {
                    tl0VarB = rl0.c(strDecodeString, "The input string is too short");
                } else {
                    g9 g9VarB = rl0.b(strDecodeString, "'-'", i5, new v2((byte) 9));
                    if (g9VarB != null) {
                        tl0VarB = g9VarB;
                    } else {
                        tl0VarB = rl0.b(strDecodeString, "'-'", i5 + 3, new v2((byte) 10));
                        if (tl0VarB == null && (tl0VarB = rl0.b(strDecodeString, "'T' or 't'", i5 + 6, new v2((byte) 11))) == null && (tl0VarB = rl0.b(strDecodeString, "':'", i5 + 9, new v2((byte) 12))) == null && (tl0VarB = rl0.b(strDecodeString, "':'", i5 + 12, new v2((byte) 13))) == null) {
                            for (int i8 = 0; i8 < 10; i8++) {
                                g9 g9VarB2 = rl0.b(strDecodeString, "an ASCII digit", rl0.b[i8] + i5, new v2((byte) 14));
                                if (g9VarB2 != null) {
                                    tl0VarB = g9VarB2;
                                }
                            }
                            int iD = rl0.d(i5 + 1, strDecodeString);
                            int iD2 = rl0.d(i5 + 4, strDecodeString);
                            int iD3 = rl0.d(i5 + 7, strDecodeString);
                            int iD4 = rl0.d(i5 + 10, strDecodeString);
                            int iD5 = rl0.d(i5 + 13, strDecodeString);
                            int i9 = i5 + 15;
                            if (strDecodeString.charAt(i9) == '.') {
                                i9 = i7;
                                int iCharAt2 = 0;
                                while (i9 < strDecodeString.length() && '0' <= (cCharAt = strDecodeString.charAt(i9)) && cCharAt < ':') {
                                    iCharAt2 = (iCharAt2 * 10) + (strDecodeString.charAt(i9) - '0');
                                    i9++;
                                }
                                int i10 = i9 - i7;
                                if (1 > i10 || i10 >= 10) {
                                    tl0VarB = rl0.c(strDecodeString, "1..9 digits are supported for the fraction of the second, got " + i10 + " digits");
                                } else {
                                    i2 = iCharAt2 * rl0.a[9 - i10];
                                }
                            } else {
                                i2 = 0;
                            }
                            if (i9 >= strDecodeString.length()) {
                                tl0VarB = rl0.c(strDecodeString, "The UTC offset at the end of the string is missing");
                            } else {
                                char cCharAt4 = strDecodeString.charAt(i9);
                                if (cCharAt4 == '+' || cCharAt4 == '-') {
                                    int length = strDecodeString.length() - i9;
                                    if (length > 9) {
                                        tl0VarB = rl0.c(strDecodeString, "The UTC offset string \"" + rl0.e(16, strDecodeString.subSequence(i9, strDecodeString.length()).toString()) + "\" is too long");
                                    } else if (length % 3 != 0) {
                                        tl0VarB = rl0.c(strDecodeString, "Invalid UTC offset string \"" + strDecodeString.subSequence(i9, strDecodeString.length()).toString() + '\"');
                                    } else {
                                        int i11 = 0;
                                        for (int i12 = 2; i11 < i12; i12 = 2) {
                                            int i13 = i9 + rl0.c[i11];
                                            if (i13 >= strDecodeString.length()) {
                                                break;
                                            }
                                            if (strDecodeString.charAt(i13) != ':') {
                                                StringBuilder sbT = b2.t(i13, "Expected ':' at index ", ", got '");
                                                sbT.append(strDecodeString.charAt(i13));
                                                sbT.append('\'');
                                                tl0VarB = rl0.c(strDecodeString, sbT.toString());
                                            } else {
                                                i11++;
                                            }
                                        }
                                        int i14 = 0;
                                        while (i14 < 6 && (i4 = rl0.d[i14] + i9) < strDecodeString.length()) {
                                            char cCharAt5 = strDecodeString.charAt(i4);
                                            int i15 = i14;
                                            if ('0' > cCharAt5 || cCharAt5 >= ':') {
                                                StringBuilder sbT2 = b2.t(i4, "Expected an ASCII digit at index ", ", got '");
                                                sbT2.append(strDecodeString.charAt(i4));
                                                sbT2.append('\'');
                                                tl0VarB = rl0.c(strDecodeString, sbT2.toString());
                                            } else {
                                                i14 = i15 + 1;
                                            }
                                        }
                                        int iD6 = rl0.d(i9 + 1, strDecodeString);
                                        int iD7 = length > 3 ? rl0.d(i9 + 4, strDecodeString) : 0;
                                        int iD8 = length > 6 ? rl0.d(i9 + 7, strDecodeString) : 0;
                                        if (iD7 > 59) {
                                            tl0VarB = rl0.c(strDecodeString, "Expected offset-minute-of-hour in 0..59, got " + iD7);
                                        } else if (iD8 > 59) {
                                            tl0VarB = rl0.c(strDecodeString, "Expected offset-second-of-minute in 0..59, got " + iD8);
                                        } else if (iD6 <= 17 || (iD6 == 18 && iD7 == 0 && iD8 == 0)) {
                                            i3 = ((iD7 * 60) + (iD6 * 3600) + iD8) * (cCharAt4 == '-' ? -1 : 1);
                                            if (1 <= iD || iD >= 13) {
                                                tl0VarB = rl0.c(strDecodeString, "Expected a month number in 1..12, got " + iD);
                                            } else if (1 > iD2) {
                                                tl0VarB = rl0.c(strDecodeString, "Expected a valid day-of-month for month " + iD + " of year " + iCharAt + ", got " + iD2);
                                            } else {
                                                int i16 = iCharAt & 3;
                                                if (iD2 > (iD != 2 ? (iD == 4 || iD == 6 || iD == 9 || iD == 11) ? 30 : 31 : i16 == 0 && (iCharAt % 100 != 0 || iCharAt % 400 == 0) ? 29 : 28)) {
                                                    tl0VarB = rl0.c(strDecodeString, "Expected a valid day-of-month for month " + iD + " of year " + iCharAt + ", got " + iD2);
                                                } else if (iD3 > 23) {
                                                    tl0VarB = rl0.c(strDecodeString, "Expected hour in 0..23, got " + iD3);
                                                } else if (iD4 > 59) {
                                                    tl0VarB = rl0.c(strDecodeString, "Expected minute-of-hour in 0..59, got " + iD4);
                                                } else if (iD5 > 59) {
                                                    tl0VarB = rl0.c(strDecodeString, "Expected second-of-minute in 0..59, got " + iD5);
                                                } else {
                                                    long j = iCharAt;
                                                    long j2 = 365 * j;
                                                    long j3 = (j >= 0 ? ((j + 399) / 400) + (((j + 3) / 4) - ((j + 99) / 100)) + j2 : j2 - ((j / (-400)) + ((j / (-4)) - (j / (-100))))) + ((long) (((iD * 367) - 362) / 12)) + ((long) (iD2 - 1));
                                                    if (iD > 2) {
                                                        j3 = (i16 != 0 || (iCharAt % 100 == 0 && iCharAt % 400 != 0)) ? j3 - 2 : (-1) + j3;
                                                    }
                                                    tl0VarB = new sl0((((j3 - 719528) * 86400) + ((long) (((iD4 * 60) + (iD3 * 3600)) + iD5))) - ((long) i3), i2);
                                                }
                                            }
                                        } else {
                                            tl0VarB = rl0.c(strDecodeString, "Expected an offset in -18:00..+18:00, got " + strDecodeString.subSequence(i9, strDecodeString.length()).toString());
                                        }
                                    }
                                } else if (cCharAt4 == 'Z' || cCharAt4 == 'z') {
                                    int i17 = i9 + 1;
                                    if (strDecodeString.length() == i17) {
                                        i3 = 0;
                                        if (1 <= iD) {
                                            tl0VarB = rl0.c(strDecodeString, "Expected a month number in 1..12, got " + iD);
                                        } else {
                                            tl0VarB = rl0.c(strDecodeString, "Expected a month number in 1..12, got " + iD);
                                        }
                                    } else {
                                        tl0VarB = rl0.c(strDecodeString, "Extra text after the instant at position " + i17);
                                    }
                                } else {
                                    tl0VarB = rl0.c(strDecodeString, "Expected the UTC offset at position " + i9 + ", got '" + cCharAt4 + '\'');
                                }
                            }
                        }
                    }
                }
            } else {
                tl0VarB = rl0.c(strDecodeString, "A '+' or '-' sign is required for year numbers longer than 4 digits");
            }
        }
        return tl0VarB.toInstant();
    }

    @Override // kotlinx.serialization.KSerializer, kotlinx.serialization.SerializationStrategy, kotlinx.serialization.DeserializationStrategy
    public final SerialDescriptor getDescriptor() {
        return a;
    }

    @Override // kotlinx.serialization.SerializationStrategy
    public final void serialize(Encoder encoder, Object obj) {
        ol0 ol0Var = (ol0) obj;
        encoder.getClass();
        ol0Var.getClass();
        encoder.encodeString(ol0Var.toString());
    }
}
