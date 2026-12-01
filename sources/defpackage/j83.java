package defpackage;

import android.content.Context;
import android.os.Bundle;
import com.google.android.gms.ads.RequestConfiguration;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j83 {
    public final String a;
    public final ArrayList b;
    public final Set c;
    public final Bundle d;
    public final String e;
    public final int f;
    public final Set g;
    public final Bundle h;
    public final Set i;
    public final boolean j;
    public final String k;
    public final int l;
    public long m = 0;

    public j83(h83 h83Var) {
        this.a = h83Var.g;
        this.b = h83Var.h;
        this.c = Collections.unmodifiableSet(h83Var.a);
        this.d = h83Var.b;
        Collections.unmodifiableMap(h83Var.c);
        this.e = h83Var.i;
        this.f = h83Var.j;
        this.g = Collections.unmodifiableSet(h83Var.d);
        this.h = h83Var.e;
        this.i = Collections.unmodifiableSet(h83Var.f);
        this.j = h83Var.k;
        this.k = h83Var.l;
        this.l = h83Var.m;
    }

    public final boolean a(Context context) {
        RequestConfiguration requestConfiguration = s93.e().i;
        ea3 ea3Var = is2.e.a;
        String strM = ea3.m(context);
        return this.g.contains(strM) || requestConfiguration.getTestDeviceIds().contains(strM);
    }
}
