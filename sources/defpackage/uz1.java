package defpackage;

import androidx.sqlite.db.SupportSQLiteDatabase;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uz1 {
    /* JADX WARN: Code duplicated, block: B:58:0x00bf  */
    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    public static zz1 a(SupportSQLiteDatabase supportSQLiteDatabase, String str) {
        tz1 tz1Var;
        int i;
        String upperCase = ty1.F(str).toString().toUpperCase(Locale.ROOT);
        upperCase.getClass();
        byte b = 2;
        int length = upperCase.length() - 2;
        byte b2 = 0;
        int i2 = -1;
        if (length >= 0) {
            int iW = 0;
            loop0: while (iW < length) {
                char cCharAt = upperCase.charAt(iW);
                if (im0.h(cCharAt, 32) > 0) {
                    if (cCharAt != '-') {
                        if (cCharAt == '/') {
                            int iW2 = iW + 1;
                            if (upperCase.charAt(iW2) == '*') {
                                do {
                                    iW2 = ty1.w(upperCase, '*', iW2 + 1, 4);
                                    if (iW2 < 0) {
                                        break loop0;
                                    }
                                    i = iW2 + 1;
                                    if (i >= length) {
                                        break;
                                    }
                                } while (upperCase.charAt(i) != '/');
                                iW = iW2 + 2;
                            }
                        }
                        i2 = iW;
                        break;
                    }
                    if (upperCase.charAt(iW + 1) != '-') {
                        i2 = iW;
                        break;
                    }
                    iW = ty1.w(upperCase, '\n', iW + 2, 4);
                    if (iW < 0) {
                        break;
                    }
                }
                iW++;
            }
        }
        sz1 sz1Var = null;
        String strSubstring = (i2 < 0 || i2 > upperCase.length()) ? null : upperCase.substring(i2, Math.min(i2 + 3, upperCase.length()));
        if (strSubstring == null) {
            return new vz1(supportSQLiteDatabase, str);
        }
        switch (strSubstring.hashCode()) {
            case 65636:
                if (!strSubstring.equals("BEG")) {
                    tz1Var = null;
                } else if (ty1.v(0, 2, upperCase, "EXCLUSIVE", false) < 0) {
                    tz1Var = ty1.v(0, 2, upperCase, "IMMEDIATE", false) < 0 ? tz1.BEGIN_DEFERRED : tz1.BEGIN_IMMEDIATE;
                } else {
                    tz1Var = tz1.BEGIN_EXCLUSIVE;
                }
                break;
            case 66913:
                if (!strSubstring.equals("COM")) {
                    tz1Var = null;
                } else {
                    tz1Var = tz1.END;
                }
                break;
            case 68795:
                if (!strSubstring.equals("END")) {
                    tz1Var = null;
                } else {
                    tz1Var = tz1.END;
                }
                break;
            case 81327:
                tz1Var = (!strSubstring.equals("ROL") || ty1.v(0, 2, upperCase, " TO ", false) >= 0) ? null : tz1.ROLLBACK;
                break;
            default:
                tz1Var = null;
                break;
        }
        if (tz1Var != null) {
            return new vz1(supportSQLiteDatabase, str, tz1Var, b);
        }
        if (strSubstring.equals("PRA")) {
            String lowerCase = upperCase.toLowerCase(Locale.ROOT);
            lowerCase.getClass();
            if (ty1.v(0, 2, ty1.C(lowerCase, "journal_mode", ""), "=", false) >= 0) {
                sz1Var = sz1.INSTANCE;
            }
        }
        if (sz1Var != null) {
            return new vz1(supportSQLiteDatabase, str, new xz1(supportSQLiteDatabase, str), b2);
        }
        int iHashCode = strSubstring.hashCode();
        return (iHashCode == 79487 ? !strSubstring.equals("PRA") : iHashCode == 81978 ? !strSubstring.equals("SEL") : !(iHashCode == 85954 && strSubstring.equals("WIT"))) ? new vz1(supportSQLiteDatabase, str) : new xz1(supportSQLiteDatabase, str);
    }
}
