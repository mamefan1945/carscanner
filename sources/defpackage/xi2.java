package defpackage;

import android.content.Context;
import android.view.LayoutInflater;
import android.view.ViewGroup;
import android.widget.TextView;
import androidx.recyclerview.widget.RecyclerView;
import java.util.Calendar;
import java.util.Iterator;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xi2 extends RecyclerView.Adapter {
    public final zw0 a;

    public xi2(zw0 zw0Var) {
        this.a = zw0Var;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final int getItemCount() {
        return this.a.c.f;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final void onBindViewHolder(RecyclerView.ViewHolder viewHolder, int i) {
        wi2 wi2Var = (wi2) viewHolder;
        zw0 zw0Var = this.a;
        int i2 = zw0Var.c.a.c + i;
        wi2Var.a.setText(String.format(Locale.getDefault(), j22.NUMBER_FORMAT, Integer.valueOf(i2)));
        TextView textView = wi2Var.a;
        Context context = textView.getContext();
        textView.setContentDescription(u92.h().get(1) == i2 ? String.format(context.getString(qh1.mtrl_picker_navigate_to_current_year_description), Integer.valueOf(i2)) : String.format(context.getString(qh1.mtrl_picker_navigate_to_year_description), Integer.valueOf(i2)));
        si siVar = zw0Var.g;
        Calendar calendarH = u92.h();
        ri riVar = (ri) (calendarH.get(1) == i2 ? siVar.f : siVar.d);
        Iterator<Long> it = zw0Var.b.getSelectedDays().iterator();
        while (it.hasNext()) {
            calendarH.setTimeInMillis(it.next().longValue());
            if (calendarH.get(1) == i2) {
                riVar = (ri) siVar.e;
            }
        }
        riVar.b(textView, null, null);
        textView.setOnClickListener(new vi2(this, i2));
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final RecyclerView.ViewHolder onCreateViewHolder(ViewGroup viewGroup, int i) {
        return new wi2((TextView) LayoutInflater.from(viewGroup.getContext()).inflate(hh1.mtrl_calendar_year, viewGroup, false));
    }
}
