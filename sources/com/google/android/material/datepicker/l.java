package com.google.android.material.datepicker;

import android.R;
import android.content.res.Resources;
import android.view.ContextThemeWrapper;
import android.view.LayoutInflater;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import android.widget.ListAdapter;
import androidx.recyclerview.widget.RecyclerView;
import defpackage.ag1;
import defpackage.hh1;
import defpackage.j11;
import defpackage.jj1;
import defpackage.pg1;
import defpackage.u92;
import java.util.Calendar;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l extends RecyclerView.Adapter {
    public final CalendarConstraints a;
    public final DateSelector b;
    public final DayViewDecorator c;
    public final g d;
    public final int e;

    public l(ContextThemeWrapper contextThemeWrapper, DateSelector dateSelector, CalendarConstraints calendarConstraints, DayViewDecorator dayViewDecorator, g gVar) {
        j11 j11Var = calendarConstraints.a;
        j11 j11Var2 = calendarConstraints.b;
        j11 j11Var3 = calendarConstraints.d;
        if (j11Var.compareTo(j11Var3) > 0) {
            jj1.h("firstPage cannot be after currentPage");
            throw null;
        }
        if (j11Var3.compareTo(j11Var2) > 0) {
            jj1.h("currentPage cannot be after lastPage");
            throw null;
        }
        int i = i.g;
        Resources resources = contextThemeWrapper.getResources();
        int i2 = ag1.mtrl_calendar_day_height;
        this.e = (resources.getDimensionPixelSize(i2) * i) + (MaterialDatePicker.h(contextThemeWrapper, R.attr.windowFullscreen) ? contextThemeWrapper.getResources().getDimensionPixelSize(i2) : 0);
        this.a = calendarConstraints;
        this.b = dateSelector;
        this.c = dayViewDecorator;
        this.d = gVar;
        setHasStableIds(true);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final int getItemCount() {
        return this.a.g;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final long getItemId(int i) {
        Calendar calendarD = u92.d(this.a.a.a);
        calendarD.add(2, i);
        calendarD.set(5, 1);
        Calendar calendarD2 = u92.d(calendarD);
        calendarD2.get(2);
        calendarD2.get(1);
        calendarD2.getMaximum(7);
        calendarD2.getActualMaximum(5);
        calendarD2.getTimeInMillis();
        return calendarD2.getTimeInMillis();
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final void onBindViewHolder(RecyclerView.ViewHolder viewHolder, int i) {
        k kVar = (k) viewHolder;
        CalendarConstraints calendarConstraints = this.a;
        Calendar calendarD = u92.d(calendarConstraints.a.a);
        calendarD.add(2, i);
        j11 j11Var = new j11(calendarD);
        kVar.a.setText(j11Var.h());
        MaterialCalendarGridView materialCalendarGridView = (MaterialCalendarGridView) kVar.b.findViewById(pg1.month_grid);
        if (materialCalendarGridView.a() == null || !j11Var.equals(materialCalendarGridView.a().a)) {
            i iVar = new i(j11Var, this.b, calendarConstraints, this.c);
            materialCalendarGridView.setNumColumns(j11Var.d);
            materialCalendarGridView.setAdapter((ListAdapter) iVar);
        } else {
            materialCalendarGridView.invalidate();
            i iVarA = materialCalendarGridView.a();
            DateSelector dateSelector = iVarA.b;
            Iterator it = iVarA.c.iterator();
            while (it.hasNext()) {
                iVarA.e(materialCalendarGridView, ((Long) it.next()).longValue());
            }
            if (dateSelector != null) {
                Iterator<Long> it2 = dateSelector.getSelectedDays().iterator();
                while (it2.hasNext()) {
                    iVarA.e(materialCalendarGridView, it2.next().longValue());
                }
                iVarA.c = dateSelector.getSelectedDays();
            }
        }
        materialCalendarGridView.setOnItemClickListener(new j(this, materialCalendarGridView));
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final RecyclerView.ViewHolder onCreateViewHolder(ViewGroup viewGroup, int i) {
        LinearLayout linearLayout = (LinearLayout) LayoutInflater.from(viewGroup.getContext()).inflate(hh1.mtrl_calendar_month_labeled, viewGroup, false);
        if (!MaterialDatePicker.h(viewGroup.getContext(), R.attr.windowFullscreen)) {
            return new k(linearLayout, false);
        }
        linearLayout.setLayoutParams(new RecyclerView.LayoutParams(-1, this.e));
        return new k(linearLayout, true);
    }
}
