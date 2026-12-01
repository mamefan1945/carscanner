package defpackage;

import android.content.Context;
import android.view.View;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.view.menu.e;
import androidx.appcompat.widget.a;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v1 extends e {
    public final /* synthetic */ a l;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public v1(a aVar, Context context, MenuBuilder menuBuilder, View view) {
        super(context, menuBuilder, view, true, of1.actionOverflowMenuStyle, 0);
        this.l = aVar;
        this.f = 8388613;
        w1 w1Var = aVar.s;
        this.h = w1Var;
        zz0 zz0Var = this.i;
        if (zz0Var != null) {
            zz0Var.setCallback(w1Var);
        }
    }

    @Override // androidx.appcompat.view.menu.e
    public final void c() {
        a aVar = this.l;
        if (((androidx.appcompat.view.menu.a) aVar).mMenu != null) {
            ((androidx.appcompat.view.menu.a) aVar).mMenu.close();
        }
        aVar.o = null;
        super.c();
    }
}
