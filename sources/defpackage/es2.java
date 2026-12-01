package defpackage;

import android.content.SharedPreferences;
import android.os.Bundle;
import org.json.JSONObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class es2 extends js2 {
    public final /* synthetic */ byte e;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public es2(String str, String str2, String str3) {
        super(1, str, str2, str3);
        this.e = (byte) 4;
    }

    @Override // defpackage.js2
    public final Object a(JSONObject jSONObject) {
        byte b = this.e;
        String str = this.b;
        switch (b) {
            case 0:
                return Boolean.valueOf(jSONObject.optBoolean(str, ((Boolean) g()).booleanValue()));
            case 1:
                return Integer.valueOf(jSONObject.optInt(str, ((Integer) g()).intValue()));
            case 2:
                return Long.valueOf(jSONObject.optLong(str, ((Long) g()).longValue()));
            case 3:
                return Float.valueOf((float) jSONObject.optDouble(str, ((Float) g()).floatValue()));
            default:
                return jSONObject.optString(str, (String) g());
        }
    }

    @Override // defpackage.js2
    public final Object b(Bundle bundle) {
        byte b = this.e;
        String str = this.b;
        switch (b) {
            case 0:
                return bundle.containsKey("com.google.android.gms.ads.flag.".concat(str)) ? Boolean.valueOf(bundle.getBoolean("com.google.android.gms.ads.flag.".concat(str))) : (Boolean) g();
            case 1:
                return bundle.containsKey("com.google.android.gms.ads.flag.".concat(str)) ? Integer.valueOf(bundle.getInt("com.google.android.gms.ads.flag.".concat(str))) : (Integer) g();
            case 2:
                return bundle.containsKey("com.google.android.gms.ads.flag.".concat(str)) ? Long.valueOf(bundle.getLong("com.google.android.gms.ads.flag.".concat(str))) : (Long) g();
            case 3:
                return bundle.containsKey("com.google.android.gms.ads.flag.".concat(str)) ? Float.valueOf(bundle.getFloat("com.google.android.gms.ads.flag.".concat(str))) : (Float) g();
            default:
                return bundle.containsKey("com.google.android.gms.ads.flag.".concat(str)) ? bundle.getString("com.google.android.gms.ads.flag.".concat(str)) : (String) g();
        }
    }

    @Override // defpackage.js2
    public final Object c(SharedPreferences sharedPreferences) {
        byte b = this.e;
        String str = this.b;
        switch (b) {
            case 0:
                return Boolean.valueOf(sharedPreferences.getBoolean(str, ((Boolean) g()).booleanValue()));
            case 1:
                return Integer.valueOf(sharedPreferences.getInt(str, ((Integer) g()).intValue()));
            case 2:
                return Long.valueOf(sharedPreferences.getLong(str, ((Long) g()).longValue()));
            case 3:
                return Float.valueOf(sharedPreferences.getFloat(str, ((Float) g()).floatValue()));
            default:
                return sharedPreferences.getString(str, (String) g());
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ es2(int i, String str, Object obj, Object obj2, byte b) {
        super(i, str, obj, obj2);
        this.e = b;
    }
}
