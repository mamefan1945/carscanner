package defpackage;

import android.content.ActivityNotFoundException;
import android.content.Context;
import android.content.Intent;
import android.util.Log;
import android.view.View;
import android.view.Window;
import androidx.appcompat.widget.l;
import androidx.recyclerview.widget.LinearLayoutManager;
import java.util.Calendar;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sw0 implements View.OnClickListener {
    public final /* synthetic */ byte a = 2;
    public final Object b;
    public final /* synthetic */ Object c;

    public sw0(l lVar) {
        this.c = lVar;
        Context context = lVar.a.getContext();
        CharSequence charSequence = lVar.j;
        p1 p1Var = new p1();
        p1Var.e = 4096;
        p1Var.g = 4096;
        p1Var.l = null;
        p1Var.m = null;
        p1Var.n = false;
        p1Var.o = false;
        p1Var.p = 16;
        p1Var.i = context;
        p1Var.a = charSequence;
        this.b = p1Var;
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        byte b = this.a;
        Object obj = this.c;
        Object obj2 = this.b;
        switch (b) {
            case 0:
                zw0 zw0Var = (zw0) obj;
                int iFindLastVisibleItemPosition = ((LinearLayoutManager) zw0Var.i.getLayoutManager()).findLastVisibleItemPosition() - 1;
                if (iFindLastVisibleItemPosition >= 0) {
                    Calendar calendarD = u92.d(((com.google.android.material.datepicker.l) obj2).a.a.a);
                    calendarD.add(2, iFindLastVisibleItemPosition);
                    zw0Var.f(new j11(calendarD));
                }
                break;
            case 1:
                l lVar = (l) obj;
                Window.Callback callback = lVar.m;
                if (callback != null && lVar.n) {
                    callback.onMenuItemSelected(0, (p1) obj2);
                    break;
                }
                break;
            default:
                try {
                    ((Context) obj2).startActivity((Intent) obj);
                } catch (ActivityNotFoundException e) {
                    Log.e("DeferredLifecycleHelper", "Failed to start resolution intent", e);
                    return;
                }
                break;
        }
    }

    public sw0(Context context, Intent intent) {
        this.b = context;
        this.c = intent;
    }

    public sw0(zw0 zw0Var, com.google.android.material.datepicker.l lVar) {
        this.c = zw0Var;
        this.b = lVar;
    }
}
