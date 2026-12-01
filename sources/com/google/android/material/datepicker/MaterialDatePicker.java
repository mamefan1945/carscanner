package com.google.android.material.datepicker;

import android.R;
import android.app.Dialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.InsetDrawable;
import android.graphics.drawable.StateListDrawable;
import android.os.Build;
import android.os.Bundle;
import android.text.TextUtils;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.TextView;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.core.graphics.ColorUtils;
import androidx.core.util.Pair;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowCompat;
import androidx.fragment.app.DialogFragment;
import androidx.fragment.app.FragmentTransaction;
import com.google.android.material.internal.CheckableImageButton;
import com.google.android.material.shape.MaterialShapeDrawable;
import defpackage.ag1;
import defpackage.bw0;
import defpackage.di1;
import defpackage.fg1;
import defpackage.hh1;
import defpackage.ix0;
import defpackage.j11;
import defpackage.jx0;
import defpackage.kx0;
import defpackage.ll0;
import defpackage.lx0;
import defpackage.nf1;
import defpackage.on;
import defpackage.pg1;
import defpackage.qh1;
import defpackage.qx0;
import defpackage.sv1;
import defpackage.ti1;
import defpackage.u00;
import defpackage.u92;
import defpackage.uh1;
import defpackage.zw0;
import java.text.SimpleDateFormat;
import java.util.Calendar;
import java.util.Iterator;
import java.util.LinkedHashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MaterialDatePicker<S> extends DialogFragment {
    public static final int INPUT_MODE_CALENDAR = 0;
    public static final int INPUT_MODE_TEXT = 1;
    public Button A;
    public boolean B;
    public CharSequence C;
    public CharSequence D;
    public final LinkedHashSet a = new LinkedHashSet();
    public final LinkedHashSet b = new LinkedHashSet();
    public final LinkedHashSet c = new LinkedHashSet();
    public final LinkedHashSet d = new LinkedHashSet();
    public int e;
    public DateSelector f;
    public m g;
    public CalendarConstraints h;
    public DayViewDecorator i;
    public zw0 j;
    public int k;
    public CharSequence l;
    public boolean m;
    public int n;
    public int o;
    public CharSequence p;
    public int q;
    public CharSequence r;
    public int s;
    public CharSequence t;
    public int u;
    public CharSequence v;
    public TextView w;
    public TextView x;
    public CheckableImageButton y;
    public MaterialShapeDrawable z;

    public static int g(Context context) {
        Resources resources = context.getResources();
        int dimensionPixelOffset = resources.getDimensionPixelOffset(ag1.mtrl_calendar_content_padding);
        Calendar calendarH = u92.h();
        calendarH.set(5, 1);
        Calendar calendarD = u92.d(calendarH);
        calendarD.get(2);
        calendarD.get(1);
        int maximum = calendarD.getMaximum(7);
        calendarD.getActualMaximum(5);
        calendarD.getTimeInMillis();
        int dimensionPixelSize = resources.getDimensionPixelSize(ag1.mtrl_calendar_day_width) * maximum;
        return ((maximum - 1) * resources.getDimensionPixelOffset(ag1.mtrl_calendar_month_horizontal_padding)) + dimensionPixelSize + (dimensionPixelOffset * 2);
    }

    public static boolean h(Context context, int i) {
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(bw0.d(context, nf1.materialCalendarStyle, zw0.class.getCanonicalName()).data, new int[]{i});
        boolean z = typedArrayObtainStyledAttributes.getBoolean(0, false);
        typedArrayObtainStyledAttributes.recycle();
        return z;
    }

    public static long thisMonthInUtcMilliseconds() {
        Calendar calendarH = u92.h();
        calendarH.set(5, 1);
        Calendar calendarD = u92.d(calendarH);
        calendarD.get(2);
        calendarD.get(1);
        calendarD.getMaximum(7);
        calendarD.getActualMaximum(5);
        return calendarD.getTimeInMillis();
    }

    public static long todayInUtcMilliseconds() {
        return u92.h().getTimeInMillis();
    }

    public boolean addOnCancelListener(DialogInterface.OnCancelListener onCancelListener) {
        return this.c.add(onCancelListener);
    }

    public boolean addOnDismissListener(DialogInterface.OnDismissListener onDismissListener) {
        return this.d.add(onDismissListener);
    }

    public boolean addOnNegativeButtonClickListener(View.OnClickListener onClickListener) {
        return this.b.add(onClickListener);
    }

    public boolean addOnPositiveButtonClickListener(MaterialPickerOnPositiveButtonClickListener<? super S> materialPickerOnPositiveButtonClickListener) {
        return this.a.add(materialPickerOnPositiveButtonClickListener);
    }

    public void clearOnCancelListeners() {
        this.c.clear();
    }

    public void clearOnDismissListeners() {
        this.d.clear();
    }

    public void clearOnNegativeButtonClickListeners() {
        this.b.clear();
    }

    public void clearOnPositiveButtonClickListeners() {
        this.a.clear();
    }

    public final DateSelector f() {
        DateSelector dateSelector = this.f;
        if (dateSelector != null) {
            return dateSelector;
        }
        DateSelector dateSelector2 = (DateSelector) getArguments().getParcelable("DATE_SELECTOR_KEY");
        this.f = dateSelector2;
        return dateSelector2;
    }

    public String getHeaderText() {
        return f().getSelectionDisplayString(getContext());
    }

    public int getInputMode() {
        return this.n;
    }

    public final S getSelection() {
        return (S) f().getSelection();
    }

    public final void i() {
        Context contextRequireContext = requireContext();
        int defaultThemeResId = this.e;
        if (defaultThemeResId == 0) {
            defaultThemeResId = f().getDefaultThemeResId(contextRequireContext);
        }
        DateSelector dateSelectorF = f();
        CalendarConstraints calendarConstraints = this.h;
        DayViewDecorator dayViewDecorator = this.i;
        zw0 zw0Var = new zw0();
        Bundle bundle = new Bundle();
        bundle.putInt("THEME_RES_ID_KEY", defaultThemeResId);
        bundle.putParcelable("GRID_SELECTOR_KEY", dateSelectorF);
        bundle.putParcelable("CALENDAR_CONSTRAINTS_KEY", calendarConstraints);
        bundle.putParcelable("DAY_VIEW_DECORATOR_KEY", dayViewDecorator);
        bundle.putParcelable("CURRENT_MONTH_KEY", calendarConstraints.d);
        zw0Var.setArguments(bundle);
        this.j = zw0Var;
        m mVar = zw0Var;
        if (this.n == 1) {
            DateSelector dateSelectorF2 = f();
            CalendarConstraints calendarConstraints2 = this.h;
            qx0 qx0Var = new qx0();
            Bundle bundle2 = new Bundle();
            bundle2.putInt("THEME_RES_ID_KEY", defaultThemeResId);
            bundle2.putParcelable("DATE_SELECTOR_KEY", dateSelectorF2);
            bundle2.putParcelable("CALENDAR_CONSTRAINTS_KEY", calendarConstraints2);
            qx0Var.setArguments(bundle2);
            mVar = qx0Var;
        }
        this.g = mVar;
        this.w.setText((this.n == 1 && getResources().getConfiguration().orientation == 2) ? this.D : this.C);
        String headerText = getHeaderText();
        this.x.setContentDescription(f().getSelectionContentDescription(requireContext()));
        this.x.setText(headerText);
        FragmentTransaction fragmentTransactionBeginTransaction = getChildFragmentManager().beginTransaction();
        fragmentTransactionBeginTransaction.replace(pg1.mtrl_calendar_frame, this.g);
        fragmentTransactionBeginTransaction.commitNow();
        this.g.e(new lx0(this));
    }

    public final void j(CheckableImageButton checkableImageButton) {
        this.y.setContentDescription(this.n == 1 ? checkableImageButton.getContext().getString(qh1.mtrl_picker_toggle_to_calendar_input_mode) : checkableImageButton.getContext().getString(qh1.mtrl_picker_toggle_to_text_input_mode));
    }

    @Override // androidx.fragment.app.DialogFragment, android.content.DialogInterface.OnCancelListener
    public final void onCancel(DialogInterface dialogInterface) {
        Iterator it = this.c.iterator();
        while (it.hasNext()) {
            ((DialogInterface.OnCancelListener) it.next()).onCancel(dialogInterface);
        }
        super.onCancel(dialogInterface);
    }

    @Override // androidx.fragment.app.DialogFragment, androidx.fragment.app.Fragment
    public final void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        if (bundle == null) {
            bundle = getArguments();
        }
        this.e = bundle.getInt("OVERRIDE_THEME_RES_ID");
        this.f = (DateSelector) bundle.getParcelable("DATE_SELECTOR_KEY");
        this.h = (CalendarConstraints) bundle.getParcelable("CALENDAR_CONSTRAINTS_KEY");
        this.i = (DayViewDecorator) bundle.getParcelable("DAY_VIEW_DECORATOR_KEY");
        this.k = bundle.getInt("TITLE_TEXT_RES_ID_KEY");
        this.l = bundle.getCharSequence("TITLE_TEXT_KEY");
        this.n = bundle.getInt("INPUT_MODE_KEY");
        this.o = bundle.getInt("POSITIVE_BUTTON_TEXT_RES_ID_KEY");
        this.p = bundle.getCharSequence("POSITIVE_BUTTON_TEXT_KEY");
        this.q = bundle.getInt("POSITIVE_BUTTON_CONTENT_DESCRIPTION_RES_ID_KEY");
        this.r = bundle.getCharSequence("POSITIVE_BUTTON_CONTENT_DESCRIPTION_KEY");
        this.s = bundle.getInt("NEGATIVE_BUTTON_TEXT_RES_ID_KEY");
        this.t = bundle.getCharSequence("NEGATIVE_BUTTON_TEXT_KEY");
        this.u = bundle.getInt("NEGATIVE_BUTTON_CONTENT_DESCRIPTION_RES_ID_KEY");
        this.v = bundle.getCharSequence("NEGATIVE_BUTTON_CONTENT_DESCRIPTION_KEY");
        CharSequence text = this.l;
        if (text == null) {
            text = requireContext().getResources().getText(this.k);
        }
        this.C = text;
        if (text != null) {
            CharSequence[] charSequenceArrSplit = TextUtils.split(String.valueOf(text), "\n");
            if (charSequenceArrSplit.length > 1) {
                text = charSequenceArrSplit[0];
            }
        } else {
            text = null;
        }
        this.D = text;
    }

    @Override // androidx.fragment.app.DialogFragment
    public final Dialog onCreateDialog(Bundle bundle) {
        Context contextRequireContext = requireContext();
        Context contextRequireContext2 = requireContext();
        int defaultThemeResId = this.e;
        if (defaultThemeResId == 0) {
            defaultThemeResId = f().getDefaultThemeResId(contextRequireContext2);
        }
        Dialog dialog = new Dialog(contextRequireContext, defaultThemeResId);
        Context context = dialog.getContext();
        this.m = h(context, R.attr.windowFullscreen);
        int i = nf1.materialCalendarStyle;
        int i2 = uh1.Widget_MaterialComponents_MaterialCalendar;
        this.z = new MaterialShapeDrawable(context, null, i, i2);
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(null, di1.MaterialCalendar, i, i2);
        int color = typedArrayObtainStyledAttributes.getColor(di1.MaterialCalendar_backgroundTint, 0);
        typedArrayObtainStyledAttributes.recycle();
        this.z.initializeElevationOverlay(context);
        this.z.setFillColor(ColorStateList.valueOf(color));
        this.z.setElevation(ViewCompat.getElevation(dialog.getWindow().getDecorView()));
        return dialog;
    }

    @Override // androidx.fragment.app.Fragment
    public final View onCreateView(LayoutInflater layoutInflater, ViewGroup viewGroup, Bundle bundle) {
        View viewInflate = layoutInflater.inflate(this.m ? hh1.mtrl_picker_fullscreen : hh1.mtrl_picker_dialog, viewGroup);
        Context context = viewInflate.getContext();
        DayViewDecorator dayViewDecorator = this.i;
        if (dayViewDecorator != null) {
            dayViewDecorator.initialize(context);
        }
        if (this.m) {
            viewInflate.findViewById(pg1.mtrl_calendar_frame).setLayoutParams(new LinearLayout.LayoutParams(g(context), -2));
        } else {
            viewInflate.findViewById(pg1.mtrl_calendar_main_pane).setLayoutParams(new LinearLayout.LayoutParams(g(context), -1));
        }
        TextView textView = (TextView) viewInflate.findViewById(pg1.mtrl_picker_header_selection_text);
        this.x = textView;
        ViewCompat.setAccessibilityLiveRegion(textView, 1);
        this.y = (CheckableImageButton) viewInflate.findViewById(pg1.mtrl_picker_header_toggle);
        this.w = (TextView) viewInflate.findViewById(pg1.mtrl_picker_title_text);
        this.y.setTag("TOGGLE_BUTTON_TAG");
        CheckableImageButton checkableImageButton = this.y;
        StateListDrawable stateListDrawable = new StateListDrawable();
        stateListDrawable.addState(new int[]{R.attr.state_checked}, AppCompatResources.getDrawable(context, fg1.material_ic_calendar_black_24dp));
        stateListDrawable.addState(new int[0], AppCompatResources.getDrawable(context, fg1.material_ic_edit_black_24dp));
        checkableImageButton.setImageDrawable(stateListDrawable);
        this.y.setChecked(this.n != 0);
        ViewCompat.setAccessibilityDelegate(this.y, null);
        j(this.y);
        this.y.setOnClickListener(new on(this, (byte) 2));
        this.A = (Button) viewInflate.findViewById(pg1.confirm_button);
        boolean zIsSelectionComplete = f().isSelectionComplete();
        Button button = this.A;
        if (zIsSelectionComplete) {
            button.setEnabled(true);
        } else {
            button.setEnabled(false);
        }
        this.A.setTag("CONFIRM_BUTTON_TAG");
        CharSequence charSequence = this.p;
        if (charSequence != null) {
            this.A.setText(charSequence);
        } else {
            int i = this.o;
            if (i != 0) {
                this.A.setText(i);
            }
        }
        CharSequence charSequence2 = this.r;
        if (charSequence2 != null) {
            this.A.setContentDescription(charSequence2);
        } else if (this.q != 0) {
            this.A.setContentDescription(getContext().getResources().getText(this.q));
        }
        this.A.setOnClickListener(new jx0(this, (byte) 0));
        Button button2 = (Button) viewInflate.findViewById(pg1.cancel_button);
        button2.setTag("CANCEL_BUTTON_TAG");
        CharSequence charSequence3 = this.t;
        if (charSequence3 != null) {
            button2.setText(charSequence3);
        } else {
            int i2 = this.s;
            if (i2 != 0) {
                button2.setText(i2);
            }
        }
        CharSequence charSequence4 = this.v;
        if (charSequence4 != null) {
            button2.setContentDescription(charSequence4);
        } else if (this.u != 0) {
            button2.setContentDescription(getContext().getResources().getText(this.u));
        }
        button2.setOnClickListener(new jx0(this, (byte) 1));
        return viewInflate;
    }

    @Override // androidx.fragment.app.DialogFragment, android.content.DialogInterface.OnDismissListener
    public final void onDismiss(DialogInterface dialogInterface) {
        Iterator it = this.d.iterator();
        while (it.hasNext()) {
            ((DialogInterface.OnDismissListener) it.next()).onDismiss(dialogInterface);
        }
        ViewGroup viewGroup = (ViewGroup) getView();
        if (viewGroup != null) {
            viewGroup.removeAllViews();
        }
        super.onDismiss(dialogInterface);
    }

    @Override // androidx.fragment.app.DialogFragment, androidx.fragment.app.Fragment
    public final void onSaveInstanceState(Bundle bundle) {
        super.onSaveInstanceState(bundle);
        bundle.putInt("OVERRIDE_THEME_RES_ID", this.e);
        bundle.putParcelable("DATE_SELECTOR_KEY", this.f);
        CalendarConstraints.Builder builder = new CalendarConstraints.Builder(this.h);
        zw0 zw0Var = this.j;
        j11 j11Var = zw0Var == null ? null : zw0Var.e;
        if (j11Var != null) {
            builder.setOpenAt(j11Var.f);
        }
        bundle.putParcelable("CALENDAR_CONSTRAINTS_KEY", builder.build());
        bundle.putParcelable("DAY_VIEW_DECORATOR_KEY", this.i);
        bundle.putInt("TITLE_TEXT_RES_ID_KEY", this.k);
        bundle.putCharSequence("TITLE_TEXT_KEY", this.l);
        bundle.putInt("INPUT_MODE_KEY", this.n);
        bundle.putInt("POSITIVE_BUTTON_TEXT_RES_ID_KEY", this.o);
        bundle.putCharSequence("POSITIVE_BUTTON_TEXT_KEY", this.p);
        bundle.putInt("POSITIVE_BUTTON_CONTENT_DESCRIPTION_RES_ID_KEY", this.q);
        bundle.putCharSequence("POSITIVE_BUTTON_CONTENT_DESCRIPTION_KEY", this.r);
        bundle.putInt("NEGATIVE_BUTTON_TEXT_RES_ID_KEY", this.s);
        bundle.putCharSequence("NEGATIVE_BUTTON_TEXT_KEY", this.t);
        bundle.putInt("NEGATIVE_BUTTON_CONTENT_DESCRIPTION_RES_ID_KEY", this.u);
        bundle.putCharSequence("NEGATIVE_BUTTON_CONTENT_DESCRIPTION_KEY", this.v);
    }

    @Override // androidx.fragment.app.DialogFragment, androidx.fragment.app.Fragment
    public final void onStart() {
        super.onStart();
        Window window = requireDialog().getWindow();
        if (this.m) {
            window.setLayout(-1, -1);
            window.setBackgroundDrawable(this.z);
            if (!this.B) {
                View viewFindViewById = requireView().findViewById(pg1.fullscreen_header);
                ColorStateList colorStateListD = u00.d(viewFindViewById.getBackground());
                Integer numValueOf = colorStateListD != null ? Integer.valueOf(colorStateListD.getDefaultColor()) : null;
                boolean z = false;
                boolean z2 = numValueOf == null || numValueOf.intValue() == 0;
                int iC = ix0.c(window.getContext(), R.attr.colorBackground, -16777216);
                if (z2) {
                    numValueOf = Integer.valueOf(iC);
                }
                WindowCompat.setDecorFitsSystemWindows(window, false);
                window.getContext();
                int alphaComponent = Build.VERSION.SDK_INT < 27 ? ColorUtils.setAlphaComponent(ix0.c(window.getContext(), R.attr.navigationBarColor, -16777216), 128) : 0;
                window.setStatusBarColor(0);
                window.setNavigationBarColor(alphaComponent);
                WindowCompat.getInsetsController(window, window.getDecorView()).setAppearanceLightStatusBars(ix0.e(0) || ix0.e(numValueOf.intValue()));
                boolean zE = ix0.e(iC);
                if (ix0.e(alphaComponent) || (alphaComponent == 0 && zE)) {
                    z = true;
                }
                WindowCompat.getInsetsController(window, window.getDecorView()).setAppearanceLightNavigationBars(z);
                ViewCompat.setOnApplyWindowInsetsListener(viewFindViewById, new kx0(viewFindViewById, viewFindViewById.getLayoutParams().height, viewFindViewById.getPaddingTop()));
                this.B = true;
            }
        } else {
            window.setLayout(-2, -2);
            int dimensionPixelOffset = getResources().getDimensionPixelOffset(ag1.mtrl_calendar_dialog_background_inset);
            Rect rect = new Rect(dimensionPixelOffset, dimensionPixelOffset, dimensionPixelOffset, dimensionPixelOffset);
            window.setBackgroundDrawable(new InsetDrawable((Drawable) this.z, dimensionPixelOffset, dimensionPixelOffset, dimensionPixelOffset, dimensionPixelOffset));
            window.getDecorView().setOnTouchListener(new ll0(requireDialog(), rect));
        }
        i();
    }

    @Override // androidx.fragment.app.DialogFragment, androidx.fragment.app.Fragment
    public final void onStop() {
        this.g.onSelectionChangedListeners.clear();
        super.onStop();
    }

    public boolean removeOnCancelListener(DialogInterface.OnCancelListener onCancelListener) {
        return this.c.remove(onCancelListener);
    }

    public boolean removeOnDismissListener(DialogInterface.OnDismissListener onDismissListener) {
        return this.d.remove(onDismissListener);
    }

    public boolean removeOnNegativeButtonClickListener(View.OnClickListener onClickListener) {
        return this.b.remove(onClickListener);
    }

    public boolean removeOnPositiveButtonClickListener(MaterialPickerOnPositiveButtonClickListener<? super S> materialPickerOnPositiveButtonClickListener) {
        return this.a.remove(materialPickerOnPositiveButtonClickListener);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder<S> {
        public final DateSelector a;
        public CalendarConstraints c;
        public DayViewDecorator d;
        public int b = 0;
        public int e = 0;
        public CharSequence f = null;
        public int g = 0;
        public CharSequence h = null;
        public int i = 0;
        public CharSequence j = null;
        public int k = 0;
        public CharSequence l = null;
        public int m = 0;
        public CharSequence n = null;
        public Object o = null;
        public int p = 0;

        public Builder(DateSelector dateSelector) {
            this.a = dateSelector;
        }

        public static <S> Builder<S> customDatePicker(DateSelector<S> dateSelector) {
            return new Builder<>(dateSelector);
        }

        public static Builder<Long> datePicker() {
            return new Builder<>(new sv1());
        }

        public static Builder<Pair<Long, Long>> dateRangePicker() {
            return new Builder<>(new ti1());
        }

        /* JADX WARN: Code duplicated, block: B:20:0x005b  */
        /* JADX WARN: Code duplicated, block: B:25:0x0077  */
        /* JADX WARN: Multi-variable type inference failed */
        public MaterialDatePicker<S> build() {
            j11 j11Var;
            CalendarConstraints calendarConstraints;
            if (this.c == null) {
                this.c = new CalendarConstraints.Builder().build();
            }
            int i = this.e;
            DateSelector dateSelector = this.a;
            if (i == 0) {
                this.e = dateSelector.getDefaultTitleResId();
            }
            Object obj = this.o;
            if (obj != null) {
                dateSelector.setSelection(obj);
            }
            CalendarConstraints calendarConstraints2 = this.c;
            if (calendarConstraints2.d == null) {
                if (dateSelector.getSelectedDays().isEmpty()) {
                    j11Var = new j11(u92.h());
                    calendarConstraints = this.c;
                    if (j11Var.compareTo(calendarConstraints.a) >= 0) {
                        j11Var = this.c.a;
                    } else {
                        j11Var = this.c.a;
                    }
                } else {
                    j11Var = j11.g(dateSelector.getSelectedDays().iterator().next().longValue());
                    CalendarConstraints calendarConstraints3 = this.c;
                    if (j11Var.compareTo(calendarConstraints3.a) < 0 || j11Var.compareTo(calendarConstraints3.b) > 0) {
                        j11Var = new j11(u92.h());
                        calendarConstraints = this.c;
                        if (j11Var.compareTo(calendarConstraints.a) >= 0 || j11Var.compareTo(calendarConstraints.b) > 0) {
                            j11Var = this.c.a;
                        }
                    }
                }
                calendarConstraints2.d = j11Var;
            }
            MaterialDatePicker<S> materialDatePicker = new MaterialDatePicker<>();
            Bundle bundle = new Bundle();
            bundle.putInt("OVERRIDE_THEME_RES_ID", this.b);
            bundle.putParcelable("DATE_SELECTOR_KEY", dateSelector);
            bundle.putParcelable("CALENDAR_CONSTRAINTS_KEY", this.c);
            bundle.putParcelable("DAY_VIEW_DECORATOR_KEY", this.d);
            bundle.putInt("TITLE_TEXT_RES_ID_KEY", this.e);
            bundle.putCharSequence("TITLE_TEXT_KEY", this.f);
            bundle.putInt("INPUT_MODE_KEY", this.p);
            bundle.putInt("POSITIVE_BUTTON_TEXT_RES_ID_KEY", this.g);
            bundle.putCharSequence("POSITIVE_BUTTON_TEXT_KEY", this.h);
            bundle.putInt("POSITIVE_BUTTON_CONTENT_DESCRIPTION_RES_ID_KEY", this.i);
            bundle.putCharSequence("POSITIVE_BUTTON_CONTENT_DESCRIPTION_KEY", this.j);
            bundle.putInt("NEGATIVE_BUTTON_TEXT_RES_ID_KEY", this.k);
            bundle.putCharSequence("NEGATIVE_BUTTON_TEXT_KEY", this.l);
            bundle.putInt("NEGATIVE_BUTTON_CONTENT_DESCRIPTION_RES_ID_KEY", this.m);
            bundle.putCharSequence("NEGATIVE_BUTTON_CONTENT_DESCRIPTION_KEY", this.n);
            materialDatePicker.setArguments(bundle);
            return materialDatePicker;
        }

        public Builder<S> setCalendarConstraints(CalendarConstraints calendarConstraints) {
            this.c = calendarConstraints;
            return this;
        }

        public Builder<S> setDayViewDecorator(DayViewDecorator dayViewDecorator) {
            this.d = dayViewDecorator;
            return this;
        }

        public Builder<S> setInputMode(int i) {
            this.p = i;
            return this;
        }

        public Builder<S> setNegativeButtonContentDescription(int i) {
            this.m = i;
            this.n = null;
            return this;
        }

        public Builder<S> setNegativeButtonText(int i) {
            this.k = i;
            this.l = null;
            return this;
        }

        public Builder<S> setPositiveButtonContentDescription(int i) {
            this.i = i;
            this.j = null;
            return this;
        }

        public Builder<S> setPositiveButtonText(int i) {
            this.g = i;
            this.h = null;
            return this;
        }

        public Builder<S> setSelection(S s) {
            this.o = s;
            return this;
        }

        public Builder<S> setTextInputFormat(SimpleDateFormat simpleDateFormat) {
            this.a.setTextInputFormat(simpleDateFormat);
            return this;
        }

        public Builder<S> setTheme(int i) {
            this.b = i;
            return this;
        }

        public Builder<S> setTitleText(int i) {
            this.e = i;
            this.f = null;
            return this;
        }

        public Builder<S> setNegativeButtonContentDescription(CharSequence charSequence) {
            this.n = charSequence;
            this.m = 0;
            return this;
        }

        public Builder<S> setNegativeButtonText(CharSequence charSequence) {
            this.l = charSequence;
            this.k = 0;
            return this;
        }

        public Builder<S> setPositiveButtonContentDescription(CharSequence charSequence) {
            this.j = charSequence;
            this.i = 0;
            return this;
        }

        public Builder<S> setPositiveButtonText(CharSequence charSequence) {
            this.h = charSequence;
            this.g = 0;
            return this;
        }

        public Builder<S> setTitleText(CharSequence charSequence) {
            this.f = charSequence;
            this.e = 0;
            return this;
        }
    }
}
