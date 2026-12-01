package com.google.android.material.datepicker;

import android.content.Context;
import android.os.Build;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.BaseAdapter;
import android.widget.TextView;
import androidx.core.util.Pair;
import defpackage.hh1;
import defpackage.j11;
import defpackage.j22;
import defpackage.qh1;
import defpackage.ri;
import defpackage.si;
import defpackage.u92;
import java.util.Calendar;
import java.util.Collection;
import java.util.Date;
import java.util.Iterator;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i extends BaseAdapter {
    public static final int g = u92.i(null).getMaximum(4);
    public static final int h = (u92.i(null).getMaximum(7) + u92.i(null).getMaximum(5)) - 1;
    public final j11 a;
    public final DateSelector b;
    public Collection c;
    public si d;
    public final CalendarConstraints e;
    public final DayViewDecorator f;

    public i(j11 j11Var, DateSelector dateSelector, CalendarConstraints calendarConstraints, DayViewDecorator dayViewDecorator) {
        this.a = j11Var;
        this.b = dateSelector;
        this.e = calendarConstraints;
        this.f = dayViewDecorator;
        this.c = dateSelector.getSelectedDays();
    }

    public final int a() {
        int firstDayOfWeek = this.e.e;
        j11 j11Var = this.a;
        Calendar calendar = j11Var.a;
        int i = calendar.get(7);
        if (firstDayOfWeek <= 0) {
            firstDayOfWeek = calendar.getFirstDayOfWeek();
        }
        int i2 = i - firstDayOfWeek;
        return i2 < 0 ? i2 + j11Var.d : i2;
    }

    @Override // android.widget.Adapter
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Long getItem(int i) {
        if (i < a() || i > c()) {
            return null;
        }
        int iA = (i - a()) + 1;
        Calendar calendarD = u92.d(this.a.a);
        calendarD.set(5, iA);
        return Long.valueOf(calendarD.getTimeInMillis());
    }

    public final int c() {
        return (a() + this.a.e) - 1;
    }

    public final void d(TextView textView, long j, int i) {
        boolean z;
        boolean z2;
        String str;
        ri riVar;
        boolean z3;
        ri riVar2;
        if (textView == null) {
            return;
        }
        Context context = textView.getContext();
        boolean z4 = u92.h().getTimeInMillis() == j;
        DateSelector dateSelector = this.b;
        Iterator<Pair<Long, Long>> it = dateSelector.getSelectedRanges().iterator();
        while (true) {
            if (!it.hasNext()) {
                z = false;
                break;
            }
            Long l = it.next().first;
            if (l != null && l.longValue() == j) {
                z = true;
                break;
            }
        }
        Iterator<Pair<Long, Long>> it2 = dateSelector.getSelectedRanges().iterator();
        while (true) {
            if (!it2.hasNext()) {
                z2 = false;
                break;
            }
            Long l2 = it2.next().second;
            if (l2 != null && l2.longValue() == j) {
                z2 = true;
                break;
            }
        }
        Calendar calendarH = u92.h();
        Calendar calendarI = u92.i(null);
        calendarI.setTimeInMillis(j);
        if (calendarH.get(1) == calendarI.get(1)) {
            Locale locale = Locale.getDefault();
            str = Build.VERSION.SDK_INT >= 24 ? u92.c("MMMMEEEEd", locale).format(new Date(j)) : u92.g(0, locale).format(new Date(j));
        } else {
            Locale locale2 = Locale.getDefault();
            str = Build.VERSION.SDK_INT >= 24 ? u92.c("yMMMMEEEEd", locale2).format(new Date(j)) : u92.g(0, locale2).format(new Date(j));
        }
        if (z4) {
            str = String.format(context.getString(qh1.mtrl_picker_today_description), str);
        }
        if (z) {
            str = String.format(context.getString(qh1.mtrl_picker_start_date_description), str);
        } else if (z2) {
            str = String.format(context.getString(qh1.mtrl_picker_end_date_description), str);
        }
        String str2 = str;
        textView.setContentDescription(str2);
        boolean zIsValid = this.e.getDateValidator().isValid(j);
        if (zIsValid) {
            textView.setEnabled(true);
            Iterator<Long> it3 = dateSelector.getSelectedDays().iterator();
            while (true) {
                if (!it3.hasNext()) {
                    z3 = false;
                    break;
                } else if (u92.a(j) == u92.a(it3.next().longValue())) {
                    z3 = true;
                    break;
                }
            }
            textView.setSelected(z3);
            if (z3) {
                riVar2 = (ri) this.d.b;
            } else {
                boolean z5 = u92.h().getTimeInMillis() == j;
                si siVar = this.d;
                riVar2 = z5 ? (ri) siVar.c : (ri) siVar.a;
            }
            riVar = riVar2;
        } else {
            textView.setEnabled(false);
            riVar = (ri) this.d.g;
            z3 = false;
        }
        DayViewDecorator dayViewDecorator = this.f;
        if (dayViewDecorator == null || i == -1) {
            riVar.b(textView, null, null);
            return;
        }
        j11 j11Var = this.a;
        int i2 = j11Var.c;
        int i3 = j11Var.b;
        riVar.b(textView, dayViewDecorator.getBackgroundColor(context, i2, i3, i, zIsValid, z3), this.f.getTextColor(context, i2, i3, i, zIsValid, z3));
        textView.setCompoundDrawables(this.f.getCompoundDrawableLeft(context, i2, i3, i, zIsValid, z3), this.f.getCompoundDrawableTop(context, i2, i3, i, zIsValid, z3), this.f.getCompoundDrawableRight(context, i2, i3, i, zIsValid, z3), this.f.getCompoundDrawableBottom(context, i2, i3, i, zIsValid, z3));
        textView.setContentDescription(this.f.getContentDescription(context, i2, i3, i, zIsValid, z3, str2));
    }

    public final void e(MaterialCalendarGridView materialCalendarGridView, long j) {
        j11 j11VarG = j11.g(j);
        j11 j11Var = this.a;
        if (j11VarG.equals(j11Var)) {
            Calendar calendarD = u92.d(j11Var.a);
            calendarD.setTimeInMillis(j);
            int i = calendarD.get(5);
            d((TextView) materialCalendarGridView.getChildAt((materialCalendarGridView.a().a() + (i - 1)) - materialCalendarGridView.getFirstVisiblePosition()), j, i);
        }
    }

    @Override // android.widget.Adapter
    public final int getCount() {
        return h;
    }

    @Override // android.widget.Adapter
    public final long getItemId(int i) {
        return i / this.a.d;
    }

    /* JADX WARN: Code duplicated, block: B:14:0x005c  */
    @Override // android.widget.Adapter
    public final View getView(int i, View view, ViewGroup viewGroup) {
        int i2;
        Context context = viewGroup.getContext();
        if (this.d == null) {
            this.d = new si(context);
        }
        TextView textView = (TextView) view;
        if (view == null) {
            textView = (TextView) LayoutInflater.from(viewGroup.getContext()).inflate(hh1.mtrl_calendar_day, viewGroup, false);
        }
        int iA = i - a();
        if (iA >= 0) {
            j11 j11Var = this.a;
            if (iA >= j11Var.e) {
                textView.setVisibility(8);
                textView.setEnabled(false);
                i2 = -1;
            } else {
                i2 = iA + 1;
                textView.setTag(j11Var);
                textView.setText(String.format(textView.getResources().getConfiguration().locale, j22.NUMBER_FORMAT, Integer.valueOf(i2)));
                textView.setVisibility(0);
                textView.setEnabled(true);
            }
        } else {
            textView.setVisibility(8);
            textView.setEnabled(false);
            i2 = -1;
        }
        Long item = getItem(i);
        if (item == null) {
            return textView;
        }
        d(textView, item.longValue(), i2);
        return textView;
    }

    @Override // android.widget.BaseAdapter, android.widget.Adapter
    public final boolean hasStableIds() {
        return true;
    }
}
