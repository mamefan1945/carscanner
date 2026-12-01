package defpackage;

import android.app.Application;
import android.content.Context;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jn2 implements x23 {
    public static jn2 k;
    public final /* synthetic */ byte a;
    public Object b;
    public Object c;
    public Object d;
    public Object e;
    public Object f;
    public Object g;
    public Object h;
    public Object i;
    public Object j;

    public jn2(Application application) {
        byte b = 0;
        this.a = (byte) 0;
        this.b = this;
        aw awVar = new aw(application);
        this.c = awVar;
        byte b2 = 1;
        xl3 xl3VarA = xl3.a(new vo2(awVar, b2));
        this.d = xl3VarA;
        xl3 xl3VarA2 = xl3.a(im0.b);
        this.e = xl3VarA2;
        xl3 xl3VarA3 = xl3.a(new qw2(new cn2(this), (byte) 3));
        this.f = xl3VarA3;
        lh3 lh3Var = new lh3(awVar, xl3VarA, b2);
        xl3 xl3VarA4 = xl3.a(new wx2((byte) 10));
        this.g = xl3VarA4;
        dp2 dp2Var = new dp2(awVar, xl3VarA, xl3.a(new lh3(awVar, xl3.a(new vo2(awVar, b)), b)));
        this.j = dp2Var;
        xl3 xl3VarA5 = xl3.a(new ao(xl3VarA2, awVar, xl3.a(new vo2(awVar, (byte) 2)), (byte) 14));
        this.h = xl3VarA5;
        this.i = xl3.a(new vn(xl3VarA, new si(awVar, xl3VarA2, xl3VarA, xl3VarA3, lh3Var, new vn(xl3VarA4, dp2Var, xl3VarA, xl3VarA5, (byte) 4), xl3VarA4, xl3VarA5), xl3VarA3, xl3VarA5, (byte) 9));
    }

    public static jn2 b(Context context) {
        jn2 jn2Var;
        synchronized (jn2.class) {
            try {
                jn2Var = k;
                if (jn2Var == null) {
                    Application application = (Application) context.getApplicationContext();
                    application.getClass();
                    jn2Var = new jn2(application);
                    k = jn2Var;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return jn2Var;
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public Object mo70a() {
        switch (this.a) {
            case 2:
                Context context = (Context) ((qw2) ((qw2) this.b).b).b;
                Object objMo70a = ((x23) this.c).mo70a();
                Object objMo70a2 = ((x23) this.d).mo70a();
                q23 q23VarB = q23.b((l03) this.e);
                Object objMo70a3 = ((x23) this.f).mo70a();
                Object objMo70a4 = ((x23) this.g).mo70a();
                return new hs2(context, (u43) objMo70a, (w13) objMo70a2, q23VarB, (j23) objMo70a3, (bz2) objMo70a4, q23.b((x23) this.h), q23.b((x23) this.i), (u73) ((x23) this.j).mo70a());
            default:
                Object objMo70a5 = ((x23) this.b).mo70a();
                return new w13((u43) objMo70a5, q23.b((l03) this.c), (s03) ((x23) this.d).mo70a(), (l93) ((x23) this.e).mo70a(), (k63) ((x23) this.f).mo70a(), (f73) ((x23) this.g).mo70a(), (g83) ((x23) this.h).mo70a(), (t83) ((x23) this.i).mo70a(), (e53) ((x23) this.j).mo70a());
        }
    }

    public /* synthetic */ jn2() {
        this.a = (byte) 1;
    }

    public /* synthetic */ jn2(x23 x23Var, x23 x23Var2, x23 x23Var3, x23 x23Var4, x23 x23Var5, x23 x23Var6, x23 x23Var7, x23 x23Var8, x23 x23Var9, byte b) {
        this.a = b;
        this.b = x23Var;
        this.c = x23Var2;
        this.d = x23Var3;
        this.e = x23Var4;
        this.f = x23Var5;
        this.g = x23Var6;
        this.h = x23Var7;
        this.i = x23Var8;
        this.j = x23Var9;
    }
}
