package defpackage;

import android.text.SpannableStringBuilder;
import android.text.TextUtils;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nf {
    public static final String c;
    public static final String d;
    public static final nf e;
    public static final nf f;
    public final boolean a;
    public final m12 b;

    static {
        m12 m12Var = q12.FIRSTSTRONG_LTR;
        c = Character.toString((char) 8206);
        d = Character.toString((char) 8207);
        e = new nf(false, m12Var);
        f = new nf(true, m12Var);
    }

    public nf(boolean z, m12 m12Var) {
        this.a = z;
        this.b = m12Var;
    }

    public static int a(CharSequence charSequence) {
        byte directionality;
        mf mfVar = new mf(charSequence);
        mfVar.c = 0;
        int i = 0;
        int i2 = 0;
        int i3 = 0;
        while (true) {
            int i4 = mfVar.c;
            if (i4 < mfVar.b && i == 0) {
                CharSequence charSequence2 = mfVar.a;
                char cCharAt = charSequence2.charAt(i4);
                mfVar.d = cCharAt;
                boolean zIsHighSurrogate = Character.isHighSurrogate(cCharAt);
                int i5 = mfVar.c;
                if (zIsHighSurrogate) {
                    int iCodePointAt = Character.codePointAt(charSequence2, i5);
                    mfVar.c = Character.charCount(iCodePointAt) + mfVar.c;
                    directionality = Character.getDirectionality(iCodePointAt);
                } else {
                    mfVar.c = i5 + 1;
                    char c2 = mfVar.d;
                    directionality = c2 < 1792 ? mf.e[c2] : Character.getDirectionality(c2);
                }
                if (directionality != 0) {
                    if (directionality == 1 || directionality == 2) {
                        if (i3 == 0) {
                            return 1;
                        }
                    } else if (directionality != 9) {
                        switch (directionality) {
                            case 14:
                            case 15:
                                i3++;
                                i2 = -1;
                                continue;
                            case 16:
                            case 17:
                                i3++;
                                i2 = 1;
                                continue;
                            case 18:
                                i3--;
                                i2 = 0;
                                continue;
                        }
                    }
                } else if (i3 == 0) {
                    return -1;
                }
                i = i3;
            }
        }
        if (i != 0) {
            if (i2 == 0) {
                while (mfVar.c > 0) {
                    switch (mfVar.a()) {
                        case 14:
                        case 15:
                            if (i == i3) {
                                return -1;
                            }
                            i3--;
                            break;
                        case 16:
                        case 17:
                            if (i == i3) {
                                return 1;
                            }
                            i3--;
                            break;
                        case 18:
                            i3++;
                            break;
                        default:
                            break;
                    }
                }
            } else {
                return i2;
            }
        }
        return 0;
    }

    public static int b(CharSequence charSequence) {
        mf mfVar = new mf(charSequence);
        mfVar.c = mfVar.b;
        int i = 0;
        while (true) {
            int i2 = i;
            while (mfVar.c > 0) {
                byte bA = mfVar.a();
                if (bA == 0) {
                    if (i == 0) {
                        return -1;
                    }
                    if (i2 == 0) {
                    }
                } else if (bA == 1 || bA == 2) {
                    if (i == 0) {
                        return 1;
                    }
                    if (i2 == 0) {
                    }
                } else if (bA != 9) {
                    switch (bA) {
                        case 14:
                        case 15:
                            if (i2 == i) {
                                return -1;
                            }
                            i--;
                            break;
                        case 16:
                        case 17:
                            if (i2 == i) {
                                return 1;
                            }
                            i--;
                            break;
                        case 18:
                            i++;
                            break;
                        default:
                            if (i2 != 0) {
                            }
                            break;
                    }
                } else {
                    continue;
                }
            }
            return 0;
        }
    }

    public static nf c() {
        return TextUtils.getLayoutDirectionFromLocale(Locale.getDefault()) == 1 ? f : e;
    }

    public final SpannableStringBuilder d(CharSequence charSequence, m12 m12Var) {
        String str;
        if (charSequence == null) {
            return null;
        }
        boolean zJ = ((o92) m12Var).j(charSequence, charSequence.length());
        SpannableStringBuilder spannableStringBuilder = new SpannableStringBuilder();
        boolean zJ2 = ((o92) (zJ ? q12.RTL : q12.LTR)).j(charSequence, charSequence.length());
        String str2 = "";
        String str3 = d;
        String str4 = c;
        boolean z = this.a;
        if (z || !(zJ2 || a(charSequence) == 1)) {
            str = (!z || (zJ2 && a(charSequence) != -1)) ? "" : str3;
        } else {
            str = str4;
        }
        spannableStringBuilder.append((CharSequence) str);
        if (zJ != z) {
            spannableStringBuilder.append(zJ ? (char) 8235 : (char) 8234);
            spannableStringBuilder.append(charSequence);
            spannableStringBuilder.append((char) 8236);
        } else {
            spannableStringBuilder.append(charSequence);
        }
        boolean zJ3 = ((o92) (zJ ? q12.RTL : q12.LTR)).j(charSequence, charSequence.length());
        if (!z && (zJ3 || b(charSequence) == 1)) {
            str2 = str4;
        } else if (z && (!zJ3 || b(charSequence) == -1)) {
            str2 = str3;
        }
        spannableStringBuilder.append((CharSequence) str2);
        return spannableStringBuilder;
    }
}
