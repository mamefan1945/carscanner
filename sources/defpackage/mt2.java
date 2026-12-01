package defpackage;

import android.app.Application;
import android.content.Context;
import java.io.File;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mt2 implements yl3, x23 {
    public final /* synthetic */ byte a;
    public final Object b;
    public final Object c;
    public final Object d;
    public final Object e;
    public final Object f;
    public final Object g;
    public final Object h;

    public mt2(aw awVar, xl3 xl3Var, xl3 xl3Var2, xl3 xl3Var3, aw awVar2, g9 g9Var, xl3 xl3Var4) {
        this.a = (byte) 0;
        this.b = awVar;
        this.c = xl3Var;
        this.f = xl3Var2;
        this.d = xl3Var3;
        this.g = awVar2;
        this.h = g9Var;
        this.e = xl3Var4;
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public Object mo70a() {
        byte b = this.a;
        Object obj = this.h;
        Object obj2 = this.g;
        Object obj3 = this.f;
        Object obj4 = this.e;
        Object obj5 = this.d;
        Object obj6 = this.c;
        Object obj7 = this.b;
        switch (b) {
            case 1:
                String str = (String) ((x23) obj7).mo70a();
                Object objMo70a = ((l03) obj6).mo70a();
                Object objMo70a2 = ((x23) obj5).mo70a();
                Context context = (Context) ((qw2) ((qw2) obj4).b).b;
                Object objMo70a3 = ((x23) obj3).mo70a();
                q23 q23VarB = q23.b((x23) obj2);
                hs2 hs2Var = (hs2) objMo70a;
                y73 y73Var = (y73) objMo70a3;
                return new r53(str != null ? new File(context.getExternalFilesDir(null), str) : context.getExternalFilesDir(null), hs2Var, context, y73Var, q23VarB);
            default:
                Object objMo70a4 = ((x23) obj7).mo70a();
                return new f73((iu2) objMo70a4, q23.b((l03) obj6), (u43) ((x23) obj5).mo70a(), q23.b((x23) obj4), (j23) ((x23) obj3).mo70a(), (ml2) ((x23) obj2).mo70a(), (u73) ((x23) obj).mo70a());
        }
    }

    @Override // defpackage.yl3
    public Object zzb() {
        Application application = (Application) ((yl3) this.b).zzb();
        return new ct2(application, (mz2) ((xl3) this.f).zzb(), (hp2) ((yl3) this.d).zzb(), (ix2) ((aw) this.g).a, (g9) this.h, (v23) ((yl3) this.e).zzb());
    }

    public /* synthetic */ mt2(x23 x23Var, l03 l03Var, x23 x23Var2, x23 x23Var3, x23 x23Var4, x23 x23Var5, x23 x23Var6, byte b) {
        this.a = b;
        this.b = x23Var;
        this.c = l03Var;
        this.d = x23Var2;
        this.e = x23Var3;
        this.f = x23Var4;
        this.g = x23Var5;
        this.h = x23Var6;
    }
}
