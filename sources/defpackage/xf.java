package defpackage;

import android.os.Bundle;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.navigation.NavType;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xf extends NavType {
    public final /* synthetic */ byte b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ xf(byte b, boolean z) {
        super(z);
        this.b = b;
    }

    @Override // androidx.navigation.NavType
    public final void a(Bundle bundle, String str, Object obj) {
        switch (this.b) {
            case 0:
                bundle.putBoolean(str, ((Boolean) obj).booleanValue());
                break;
            case 1:
                bundle.putFloat(str, ((Number) obj).floatValue());
                break;
            case 2:
                bundle.putInt(str, ((Number) obj).intValue());
                break;
            case 3:
                bundle.putLong(str, ((Number) obj).longValue());
                break;
            case 4:
                bundle.putInt(str, ((Number) obj).intValue());
                break;
            default:
                String str2 = (String) obj;
                if (str2 == null) {
                    bundle.putString(str, null);
                } else {
                    bundle.putString(str, str2);
                }
                break;
        }
    }

    @Override // androidx.navigation.NavType
    public final Object get(Bundle bundle, String str) {
        switch (this.b) {
            case 0:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                boolean z = bundle.getBoolean(str, false);
                if (z || !bundle.getBoolean(str, true)) {
                    return Boolean.valueOf(z);
                }
                pw2.g(str);
                throw null;
            case 1:
                bundle.getClass();
                str.getClass();
                float f = bundle.getFloat(str, Float.MIN_VALUE);
                if (f != Float.MIN_VALUE || bundle.getFloat(str, Float.MAX_VALUE) != Float.MAX_VALUE) {
                    return Float.valueOf(f);
                }
                pw2.g(str);
                throw null;
            case 2:
                bundle.getClass();
                str.getClass();
                return Integer.valueOf(uy1.d(bundle, str));
            case 3:
                bundle.getClass();
                str.getClass();
                long j = bundle.getLong(str, Long.MIN_VALUE);
                if (j != Long.MIN_VALUE || bundle.getLong(str, hu0.MAX_VALUE) != hu0.MAX_VALUE) {
                    return Long.valueOf(j);
                }
                pw2.g(str);
                throw null;
            case 4:
                bundle.getClass();
                str.getClass();
                return Integer.valueOf(uy1.d(bundle, str));
            default:
                bundle.getClass();
                str.getClass();
                if (!bundle.containsKey(str) || uy1.f(bundle, str)) {
                    return null;
                }
                String string = bundle.getString(str);
                if (string != null) {
                    return string;
                }
                pw2.g(str);
                throw null;
        }
    }

    @Override // androidx.navigation.NavType
    public final String getName() {
        switch (this.b) {
            case 0:
                return TypedValues.Custom.S_BOOLEAN;
            case 1:
                return TypedValues.Custom.S_FLOAT;
            case 2:
                return TypedValues.Custom.S_INT;
            case 3:
                return "long";
            case 4:
                return TypedValues.Custom.S_REFERENCE;
            default:
                return TypedValues.Custom.S_STRING;
        }
    }

    @Override // androidx.navigation.NavType
    public final Object parseValue(String str) {
        int i;
        long j;
        int i2;
        boolean z = true;
        switch (this.b) {
            case 0:
                str.getClass();
                if (!str.equals("true")) {
                    if (!str.equals("false")) {
                        jj1.h("A boolean NavType only accepts \"true\" or \"false\" values.");
                        return null;
                    }
                    z = false;
                }
                return Boolean.valueOf(z);
            case 1:
                str.getClass();
                return Float.valueOf(Float.parseFloat(str));
            case 2:
                str.getClass();
                if (str.startsWith("0x")) {
                    String strSubstring = str.substring(2);
                    px2.e(16);
                    i = Integer.parseInt(strSubstring, 16);
                } else {
                    i = Integer.parseInt(str);
                }
                return Integer.valueOf(i);
            case 3:
                str.getClass();
                String strSubstring2 = str.endsWith("L") ? str.substring(0, str.length() - 1) : str;
                if (str.startsWith("0x")) {
                    String strSubstring3 = strSubstring2.substring(2);
                    px2.e(16);
                    j = Long.parseLong(strSubstring3, 16);
                } else {
                    j = Long.parseLong(strSubstring2);
                }
                return Long.valueOf(j);
            case 4:
                str.getClass();
                if (str.startsWith("0x")) {
                    String strSubstring4 = str.substring(2);
                    px2.e(16);
                    i2 = Integer.parseInt(strSubstring4, 16);
                } else {
                    i2 = Integer.parseInt(str);
                }
                return Integer.valueOf(i2);
            default:
                str.getClass();
                if (str.equals("null")) {
                    return null;
                }
                return str;
        }
    }

    @Override // androidx.navigation.NavType
    public String serializeAsValue(Object obj) {
        switch (this.b) {
            case 5:
                String str = (String) obj;
                return str != null ? l41.a(l41.INSTANCE, str) : "null";
            default:
                return super.serializeAsValue(obj);
        }
    }
}
