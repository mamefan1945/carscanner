package defpackage;

import android.app.Application;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.Paint;
import android.os.Handler;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class si implements yl3 {
    public final Object a;
    public final Object b;
    public final Object c;
    public final Object d;
    public final Object e;
    public final Object f;
    public final Object g;
    public final Object h;

    public si(Context context) {
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(bw0.d(context, nf1.materialCalendarStyle, zw0.class.getCanonicalName()).data, di1.MaterialCalendar);
        this.a = ri.a(context, typedArrayObtainStyledAttributes.getResourceId(di1.MaterialCalendar_dayStyle, 0));
        this.g = ri.a(context, typedArrayObtainStyledAttributes.getResourceId(di1.MaterialCalendar_dayInvalidStyle, 0));
        this.b = ri.a(context, typedArrayObtainStyledAttributes.getResourceId(di1.MaterialCalendar_daySelectedStyle, 0));
        this.c = ri.a(context, typedArrayObtainStyledAttributes.getResourceId(di1.MaterialCalendar_dayTodayStyle, 0));
        ColorStateList colorStateListB = nx0.b(context, typedArrayObtainStyledAttributes, di1.MaterialCalendar_rangeFillColor);
        this.d = ri.a(context, typedArrayObtainStyledAttributes.getResourceId(di1.MaterialCalendar_yearStyle, 0));
        this.e = ri.a(context, typedArrayObtainStyledAttributes.getResourceId(di1.MaterialCalendar_yearSelectedStyle, 0));
        this.f = ri.a(context, typedArrayObtainStyledAttributes.getResourceId(di1.MaterialCalendar_yearTodayStyle, 0));
        Paint paint = new Paint();
        this.h = paint;
        paint.setColor(colorStateListB.getDefaultColor());
        typedArrayObtainStyledAttributes.recycle();
    }

    @Override // defpackage.yl3
    /* JADX INFO: renamed from: a, reason: merged with bridge method [inline-methods] */
    public om3 zzb() {
        Application application = (Application) ((aw) this.a).a;
        Handler handler = w33.zza;
        gw.v(handler);
        Executor executor = w33.zzb;
        gw.v(executor);
        return new om3(application, handler, executor, (hp2) ((xl3) this.c).zzb(), (kw2) ((xl3) this.d).zzb(), ((lh3) this.e).a(), ((vn) this.f).e(), (l73) ((xl3) this.g).zzb(), (v23) ((xl3) this.h).zzb());
    }

    public si(aw awVar, xl3 xl3Var, xl3 xl3Var2, xl3 xl3Var3, lh3 lh3Var, vn vnVar, xl3 xl3Var4, xl3 xl3Var5) {
        this.a = awVar;
        this.b = xl3Var;
        this.c = xl3Var2;
        this.d = xl3Var3;
        this.e = lh3Var;
        this.f = vnVar;
        this.g = xl3Var4;
        this.h = xl3Var5;
    }
}
