package defpackage;

import android.content.SharedPreferences;
import android.os.Bundle;
import java.util.ArrayList;
import org.json.JSONObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class js2 {
    public final byte a;
    public final String b;
    public final Object c;
    public final Object d;

    /* JADX WARN: Multi-variable type inference failed */
    public js2(int i, String str, Object obj, Object obj2) {
        this.a = i;
        this.b = str;
        this.c = obj;
        this.d = obj2;
        ((ArrayList) rs2.d.a.b).add(this);
    }

    public static es2 d(int i, int i2, String str) {
        return new es2(1, str, Integer.valueOf(i), Integer.valueOf(i2), (byte) 1);
    }

    public static es2 e(String str, long j, long j2) {
        return new es2(1, str, Long.valueOf(j), Long.valueOf(j2), (byte) 2);
    }

    public static void f() {
        ((ArrayList) rs2.d.a.c).add(new es2(1, "gads:sdk_core_constants:experiment_id", null, null, (byte) 4));
    }

    public abstract Object a(JSONObject jSONObject);

    public abstract Object b(Bundle bundle);

    public abstract Object c(SharedPreferences sharedPreferences);

    public final Object g() {
        return rs2.d.c.i ? this.d : this.c;
    }
}
