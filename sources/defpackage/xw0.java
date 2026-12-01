package defpackage;

import android.view.View;
import androidx.recyclerview.widget.LinearLayoutManager;
import com.google.android.material.datepicker.l;
import java.util.Calendar;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xw0 implements View.OnClickListener {
    public final /* synthetic */ l a;
    public final /* synthetic */ zw0 b;

    public xw0(zw0 zw0Var, l lVar) {
        this.b = zw0Var;
        this.a = lVar;
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        zw0 zw0Var = this.b;
        int iFindFirstVisibleItemPosition = ((LinearLayoutManager) zw0Var.i.getLayoutManager()).findFirstVisibleItemPosition() + 1;
        if (iFindFirstVisibleItemPosition < zw0Var.i.getAdapter().getItemCount()) {
            Calendar calendarD = u92.d(this.a.a.a.a);
            calendarD.add(2, iFindFirstVisibleItemPosition);
            zw0Var.f(new j11(calendarD));
        }
    }
}
