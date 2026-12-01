package defpackage;

import android.content.SharedPreferences;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qs2 {
    public final String a;
    public final Object b;
    public final byte c;

    /* JADX WARN: Multi-variable type inference failed */
    public qs2(Object obj, String str, int i) {
        this.a = str;
        this.b = obj;
        this.c = i;
    }

    public static qs2 a(String str, boolean z) {
        return new qs2(Boolean.valueOf(z), str, 1);
    }

    public final Object b() {
        ks2 ks2Var = (ks2) ft2.a.get();
        Object obj = this.b;
        if (ks2Var == null) {
            if (ft2.b.get() == null) {
                return obj;
            }
            ui2.a();
            return null;
        }
        SharedPreferences sharedPreferences = ks2Var.a;
        int i = this.c - 1;
        String str = this.a;
        if (i == 0) {
            boolean zBooleanValue = ((Boolean) obj).booleanValue();
            try {
                return Boolean.valueOf(sharedPreferences.getBoolean(str, zBooleanValue));
            } catch (ClassCastException unused) {
                return Boolean.valueOf(sharedPreferences.getString(str, String.valueOf(zBooleanValue)));
            }
        }
        if (i == 1) {
            long jLongValue = ((Long) obj).longValue();
            try {
                return Long.valueOf(sharedPreferences.getLong(str, jLongValue));
            } catch (ClassCastException unused2) {
                return Long.valueOf(sharedPreferences.getInt(str, (int) jLongValue));
            }
        }
        if (i != 2) {
            return sharedPreferences.getString(str, (String) obj);
        }
        double dDoubleValue = ((Double) obj).doubleValue();
        try {
            return Double.valueOf(sharedPreferences.getFloat(str, (float) dDoubleValue));
        } catch (ClassCastException unused3) {
            return Double.valueOf(sharedPreferences.getString(str, String.valueOf(dDoubleValue)));
        }
    }
}
