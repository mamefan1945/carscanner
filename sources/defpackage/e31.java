package defpackage;

import androidx.navigation.NavBackStackEntry;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class e31 implements Function1 {
    public final /* synthetic */ mj1 a;
    public final /* synthetic */ mj1 b;
    public final /* synthetic */ i31 c;
    public final /* synthetic */ boolean d;
    public final /* synthetic */ cb e;

    public /* synthetic */ e31(mj1 mj1Var, mj1 mj1Var2, i31 i31Var, boolean z, cb cbVar) {
        this.a = mj1Var;
        this.b = mj1Var2;
        this.c = i31Var;
        this.d = z;
        this.e = cbVar;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        NavBackStackEntry navBackStackEntry = (NavBackStackEntry) obj;
        navBackStackEntry.getClass();
        this.a.element = true;
        this.b.element = true;
        this.c.y(navBackStackEntry, this.d, this.e);
        return w82.INSTANCE;
    }
}
