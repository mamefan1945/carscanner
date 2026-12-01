package defpackage;

import android.content.Context;
import android.content.res.Resources;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import android.text.TextUtils;
import android.util.DisplayMetrics;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.EditText;
import androidx.core.util.Pair;
import com.google.android.material.datepicker.CalendarConstraints;
import com.google.android.material.datepicker.DateSelector;
import com.google.android.material.datepicker.MaterialDatePicker;
import com.google.android.material.datepicker.OnSelectionChangedListener;
import com.google.android.material.textfield.TextInputLayout;
import java.text.DateFormat;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Locale;
import java.util.TimeZone;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ti1 implements DateSelector {
    public static final Parcelable.Creator<ti1> CREATOR = new tl3((byte) 12);
    public CharSequence a;
    public String b;
    public Long c = null;
    public Long d = null;
    public Long e = null;
    public Long f = null;
    public SimpleDateFormat g;

    public final void a(TextInputLayout textInputLayout, TextInputLayout textInputLayout2, OnSelectionChangedListener onSelectionChangedListener) {
        Long l = this.e;
        if (l == null || this.f == null) {
            if (textInputLayout.getError() != null && this.b.contentEquals(textInputLayout.getError())) {
                textInputLayout.setError(null);
            }
            if (textInputLayout2.getError() != null && " ".contentEquals(textInputLayout2.getError())) {
                textInputLayout2.setError(null);
            }
            onSelectionChangedListener.onIncompleteSelectionChanged();
        } else if (l.longValue() <= this.f.longValue()) {
            Long l2 = this.e;
            this.c = l2;
            Long l3 = this.f;
            this.d = l3;
            onSelectionChangedListener.a(new Pair(l2, l3));
        } else {
            textInputLayout.setError(this.b);
            textInputLayout2.setError(" ");
            onSelectionChangedListener.onIncompleteSelectionChanged();
        }
        if (!TextUtils.isEmpty(textInputLayout.getError())) {
            this.a = textInputLayout.getError();
        } else if (TextUtils.isEmpty(textInputLayout2.getError())) {
            this.a = null;
        } else {
            this.a = textInputLayout2.getError();
        }
    }

    @Override // android.os.Parcelable
    public final int describeContents() {
        return 0;
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final int getDefaultThemeResId(Context context) {
        Resources resources = context.getResources();
        DisplayMetrics displayMetrics = resources.getDisplayMetrics();
        return bw0.d(context, Math.min(displayMetrics.widthPixels, displayMetrics.heightPixels) > resources.getDimensionPixelSize(ag1.mtrl_calendar_maximum_default_fullscreen_minor_axis) ? nf1.materialCalendarTheme : nf1.materialCalendarFullscreenTheme, MaterialDatePicker.class.getCanonicalName()).data;
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final int getDefaultTitleResId() {
        return qh1.mtrl_picker_range_header_title;
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final String getError() {
        if (TextUtils.isEmpty(this.a)) {
            return null;
        }
        return this.a.toString();
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final Collection getSelectedDays() {
        ArrayList arrayList = new ArrayList();
        Long l = this.c;
        if (l != null) {
            arrayList.add(l);
        }
        Long l2 = this.d;
        if (l2 != null) {
            arrayList.add(l2);
        }
        return arrayList;
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final Collection getSelectedRanges() {
        ArrayList arrayList = new ArrayList();
        arrayList.add(new Pair(this.c, this.d));
        return arrayList;
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final Object getSelection() {
        return new Pair(this.c, this.d);
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final String getSelectionContentDescription(Context context) {
        Resources resources = context.getResources();
        Pair pairM = im0.m(this.c, this.d);
        Object obj = pairM.first;
        String string = obj == null ? resources.getString(qh1.mtrl_picker_announce_current_selection_none) : (String) obj;
        Object obj2 = pairM.second;
        return resources.getString(qh1.mtrl_picker_announce_current_range_selection, string, obj2 == null ? resources.getString(qh1.mtrl_picker_announce_current_selection_none) : (String) obj2);
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final String getSelectionDisplayString(Context context) {
        Resources resources = context.getResources();
        Long l = this.c;
        if (l == null && this.d == null) {
            return resources.getString(qh1.mtrl_picker_range_header_unselected);
        }
        Long l2 = this.d;
        if (l2 == null) {
            return resources.getString(qh1.mtrl_picker_range_header_only_start_selected, im0.n(l.longValue()));
        }
        if (l == null) {
            return resources.getString(qh1.mtrl_picker_range_header_only_end_selected, im0.n(l2.longValue()));
        }
        Pair pairM = im0.m(l, l2);
        return resources.getString(qh1.mtrl_picker_range_header_selected, pairM.first, pairM.second);
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final boolean isSelectionComplete() {
        Long l = this.c;
        return (l == null || this.d == null || l.longValue() > this.d.longValue()) ? false : true;
    }

    /* JADX WARN: Code duplicated, block: B:12:0x004b  */
    @Override // com.google.android.material.datepicker.DateSelector
    public final View onCreateTextInputView(LayoutInflater layoutInflater, ViewGroup viewGroup, Bundle bundle, CalendarConstraints calendarConstraints, OnSelectionChangedListener onSelectionChangedListener) {
        View viewInflate = layoutInflater.inflate(hh1.mtrl_picker_text_input_date_range, viewGroup, false);
        TextInputLayout textInputLayout = (TextInputLayout) viewInflate.findViewById(pg1.mtrl_picker_text_input_range_start);
        TextInputLayout textInputLayout2 = (TextInputLayout) viewInflate.findViewById(pg1.mtrl_picker_text_input_range_end);
        EditText editText = textInputLayout.getEditText();
        EditText editText2 = textInputLayout2.getEditText();
        String str = Build.MANUFACTURER;
        if ((str != null ? str.toLowerCase(Locale.ENGLISH) : "").equals("lge")) {
            editText.setInputType(17);
            editText2.setInputType(17);
        } else {
            if ((str != null ? str.toLowerCase(Locale.ENGLISH) : "").equals("samsung")) {
                editText.setInputType(17);
                editText2.setInputType(17);
            }
        }
        this.b = viewInflate.getResources().getString(qh1.mtrl_picker_invalid_range);
        SimpleDateFormat simpleDateFormatE = this.g;
        boolean z = simpleDateFormatE != null;
        if (!z) {
            simpleDateFormatE = u92.e();
        }
        SimpleDateFormat simpleDateFormat = simpleDateFormatE;
        Long l = this.c;
        if (l != null) {
            editText.setText(simpleDateFormat.format(l));
            this.e = this.c;
        }
        Long l2 = this.d;
        if (l2 != null) {
            editText2.setText(simpleDateFormat.format(l2));
            this.f = this.d;
        }
        String pattern = z ? simpleDateFormat.toPattern() : u92.f(viewInflate.getResources(), simpleDateFormat);
        textInputLayout.setPlaceholderText(pattern);
        textInputLayout2.setPlaceholderText(pattern);
        editText.addTextChangedListener(new si1(this, pattern, simpleDateFormat, textInputLayout, calendarConstraints, textInputLayout, textInputLayout2, onSelectionChangedListener, (byte) 0));
        editText2.addTextChangedListener(new si1(this, pattern, simpleDateFormat, textInputLayout2, calendarConstraints, textInputLayout, textInputLayout2, onSelectionChangedListener, (byte) 1));
        b2.D(editText, editText2);
        return viewInflate;
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final void select(long j) {
        Long l = this.c;
        if (l == null) {
            this.c = Long.valueOf(j);
        } else if (this.d == null && l.longValue() <= j) {
            this.d = Long.valueOf(j);
        } else {
            this.d = null;
            this.c = Long.valueOf(j);
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // com.google.android.material.datepicker.DateSelector
    public final void setSelection(Object obj) {
        Pair pair = (Pair) obj;
        F f = pair.first;
        if (f != 0 && pair.second != 0 && ((Long) f).longValue() > ((Long) pair.second).longValue()) {
            p5.g();
            return;
        }
        F f2 = pair.first;
        this.c = f2 == 0 ? null : Long.valueOf(u92.a(((Long) f2).longValue()));
        S s = pair.second;
        this.d = s != 0 ? Long.valueOf(u92.a(((Long) s).longValue())) : null;
    }

    @Override // com.google.android.material.datepicker.DateSelector
    public final void setTextInputFormat(SimpleDateFormat simpleDateFormat) {
        if (simpleDateFormat != null) {
            AtomicReference atomicReference = u92.a;
            DateFormat dateFormat = (DateFormat) simpleDateFormat.clone();
            dateFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
            simpleDateFormat = (SimpleDateFormat) dateFormat;
        }
        this.g = simpleDateFormat;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        parcel.writeValue(this.c);
        parcel.writeValue(this.d);
    }
}
