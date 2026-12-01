package androidx.appcompat.view.menu;

import android.content.Context;
import android.graphics.Point;
import android.graphics.Rect;
import android.view.Display;
import android.view.Gravity;
import android.view.View;
import android.view.WindowManager;
import android.widget.PopupWindow;
import defpackage.a01;
import defpackage.bg1;
import defpackage.zz0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class e {
    public final Context a;
    public final MenuBuilder b;
    public final boolean c;
    public final int d;
    public View e;
    public boolean g;
    public MenuPresenter.Callback h;
    public zz0 i;
    public PopupWindow.OnDismissListener j;
    public int f = 8388611;
    public final a01 k = new a01(this);

    public e(Context context, MenuBuilder menuBuilder, View view, boolean z, int i, int i2) {
        this.a = context;
        this.b = menuBuilder;
        this.e = view;
        this.c = z;
        this.d = i;
    }

    public final zz0 a() {
        zz0 fVar = this.i;
        if (fVar == null) {
            Context context = this.a;
            Display defaultDisplay = ((WindowManager) context.getSystemService("window")).getDefaultDisplay();
            Point point = new Point();
            defaultDisplay.getRealSize(point);
            if (Math.min(point.x, point.y) >= context.getResources().getDimensionPixelSize(bg1.abc_cascading_menus_min_smallest_width)) {
                fVar = new b(context, this.e, this.d, this.c);
            } else {
                fVar = new f(this.a, this.b, this.e, this.d, this.c);
            }
            fVar.c(this.b);
            fVar.j(this.k);
            fVar.e(this.e);
            fVar.setCallback(this.h);
            fVar.f(this.g);
            fVar.g(this.f);
            this.i = fVar;
        }
        return fVar;
    }

    public final boolean b() {
        zz0 zz0Var = this.i;
        return zz0Var != null && zz0Var.a();
    }

    public void c() {
        this.i = null;
        PopupWindow.OnDismissListener onDismissListener = this.j;
        if (onDismissListener != null) {
            onDismissListener.onDismiss();
        }
    }

    public final void d(int i, int i2, boolean z, boolean z2) {
        zz0 zz0VarA = a();
        zz0VarA.k(z2);
        if (z) {
            if ((Gravity.getAbsoluteGravity(this.f, this.e.getLayoutDirection()) & 7) == 5) {
                i -= this.e.getWidth();
            }
            zz0VarA.i(i);
            zz0VarA.l(i2);
            int i3 = (int) ((this.a.getResources().getDisplayMetrics().density * 48.0f) / 2.0f);
            zz0VarA.a = new Rect(i - i3, i2 - i3, i + i3, i2 + i3);
        }
        zz0VarA.b();
    }
}
