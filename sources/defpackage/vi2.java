package defpackage;

import android.view.View;
import com.google.android.material.datepicker.CalendarConstraints;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vi2 implements View.OnClickListener {
    public final /* synthetic */ int a;
    public final /* synthetic */ xi2 b;

    public vi2(xi2 xi2Var, int i) {
        this.b = xi2Var;
        this.a = i;
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        zw0 zw0Var = this.b.a;
        j11 j11VarE = j11.e(this.a, zw0Var.e.b);
        CalendarConstraints calendarConstraints = zw0Var.c;
        j11 j11Var = calendarConstraints.b;
        j11 j11Var2 = calendarConstraints.a;
        if (j11VarE.compareTo(j11Var2) < 0) {
            j11VarE = j11Var2;
        } else if (j11VarE.compareTo(j11Var) > 0) {
            j11VarE = j11Var;
        }
        zw0Var.f(j11VarE);
        zw0Var.g(yw0.DAY);
    }
}
