package defpackage;

import android.os.Bundle;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleRegistry;
import androidx.lifecycle.y;
import androidx.lifecycle.z;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavDestination;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v21 {
    public final NavBackStackEntry a;
    public final NavDestination b;
    public final Bundle c;
    public Lifecycle.State d;
    public final n41 e;
    public final String f;
    public final Bundle g;
    public final rq1 h;
    public boolean i;
    public final LifecycleRegistry j;
    public Lifecycle.State k;
    public final z l;
    public final j02 m;

    public v21(NavBackStackEntry navBackStackEntry) {
        this.a = navBackStackEntry;
        this.b = navBackStackEntry.getDestination();
        this.c = navBackStackEntry.c;
        this.d = navBackStackEntry.d;
        this.e = navBackStackEntry.e;
        this.f = navBackStackEntry.getId();
        this.g = navBackStackEntry.g;
        rq1.Companion.getClass();
        this.h = qq1.a(navBackStackEntry);
        j02 j02Var = new j02(new m3((byte) 4));
        this.j = new LifecycleRegistry(navBackStackEntry);
        this.k = Lifecycle.State.INITIALIZED;
        this.l = (z) j02Var.getValue();
        this.m = new j02(new m3((byte) 5));
    }

    public final void a() {
        if (!this.i) {
            rq1 rq1Var = this.h;
            rq1Var.a.a();
            this.i = true;
            if (this.e != null) {
                y.b(this.a);
            }
            rq1Var.a(this.g);
        }
        int iOrdinal = this.d.ordinal();
        int iOrdinal2 = this.k.ordinal();
        LifecycleRegistry lifecycleRegistry = this.j;
        if (iOrdinal < iOrdinal2) {
            lifecycleRegistry.setCurrentState(this.d);
        } else {
            lifecycleRegistry.setCurrentState(this.k);
        }
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append(pj1.a(NavBackStackEntry.class).getSimpleName());
        sb.append("(" + this.f + ')');
        sb.append(" destination=");
        sb.append(this.b);
        return sb.toString();
    }
}
