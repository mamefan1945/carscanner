package defpackage;

import android.os.Build;
import android.text.format.DateUtils;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;
import com.google.android.material.button.MaterialButton;
import com.google.android.material.datepicker.CalendarConstraints;
import com.google.android.material.datepicker.l;
import java.util.Calendar;
import java.util.Date;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ww0 extends RecyclerView.OnScrollListener {
    public final /* synthetic */ l a;
    public final /* synthetic */ MaterialButton b;
    public final /* synthetic */ zw0 c;

    public ww0(zw0 zw0Var, l lVar, MaterialButton materialButton) {
        this.c = zw0Var;
        this.a = lVar;
        this.b = materialButton;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.OnScrollListener
    public final void onScrollStateChanged(RecyclerView recyclerView, int i) {
        if (i == 0) {
            recyclerView.announceForAccessibility(this.b.getText());
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.OnScrollListener
    public final void onScrolled(RecyclerView recyclerView, int i, int i2) {
        CalendarConstraints calendarConstraints = this.a.a;
        zw0 zw0Var = this.c;
        RecyclerView recyclerView2 = zw0Var.i;
        int iFindFirstVisibleItemPosition = i < 0 ? ((LinearLayoutManager) recyclerView2.getLayoutManager()).findFirstVisibleItemPosition() : ((LinearLayoutManager) recyclerView2.getLayoutManager()).findLastVisibleItemPosition();
        Calendar calendarD = u92.d(calendarConstraints.a.a);
        calendarD.add(2, iFindFirstVisibleItemPosition);
        zw0Var.e = new j11(calendarD);
        Calendar calendarD2 = u92.d(calendarConstraints.a.a);
        calendarD2.add(2, iFindFirstVisibleItemPosition);
        calendarD2.set(5, 1);
        Calendar calendarD3 = u92.d(calendarD2);
        calendarD3.get(2);
        calendarD3.get(1);
        calendarD3.getMaximum(7);
        calendarD3.getActualMaximum(5);
        calendarD3.getTimeInMillis();
        long timeInMillis = calendarD3.getTimeInMillis();
        this.b.setText(Build.VERSION.SDK_INT >= 24 ? u92.c("yMMMM", Locale.getDefault()).format(new Date(timeInMillis)) : DateUtils.formatDateTime(null, timeInMillis, 8228));
    }
}
