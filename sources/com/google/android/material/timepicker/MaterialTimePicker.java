package com.google.android.material.timepicker;

import android.app.Dialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.os.Bundle;
import android.text.TextUtils;
import android.util.Pair;
import android.util.TypedValue;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewStub;
import android.view.Window;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.TextView;
import androidx.core.view.ViewCompat;
import androidx.fragment.app.DialogFragment;
import com.google.android.material.button.MaterialButton;
import com.google.android.material.shape.MaterialShapeDrawable;
import defpackage.b2;
import defpackage.bw0;
import defpackage.di1;
import defpackage.hh1;
import defpackage.j22;
import defpackage.jj1;
import defpackage.k2;
import defpackage.n22;
import defpackage.nf1;
import defpackage.pg1;
import defpackage.qh1;
import defpackage.r22;
import defpackage.sx0;
import defpackage.uh1;
import java.util.Iterator;
import java.util.LinkedHashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MaterialTimePicker extends DialogFragment implements r22 {
    public static final int INPUT_MODE_CLOCK = 0;
    public static final int INPUT_MODE_KEYBOARD = 1;
    public TimePickerView e;
    public ViewStub f;
    public e g;
    public g h;
    public n22 i;
    public int j;
    public int k;
    public CharSequence m;
    public CharSequence o;
    public CharSequence q;
    public MaterialButton r;
    public Button s;
    public j22 u;
    public final LinkedHashSet a = new LinkedHashSet();
    public final LinkedHashSet b = new LinkedHashSet();
    public final LinkedHashSet c = new LinkedHashSet();
    public final LinkedHashSet d = new LinkedHashSet();
    public int l = 0;
    public int n = 0;
    public int p = 0;
    public int t = 0;
    public int v = 0;

    public boolean addOnCancelListener(DialogInterface.OnCancelListener onCancelListener) {
        return this.c.add(onCancelListener);
    }

    public boolean addOnDismissListener(DialogInterface.OnDismissListener onDismissListener) {
        return this.d.add(onDismissListener);
    }

    public boolean addOnNegativeButtonClickListener(View.OnClickListener onClickListener) {
        return this.b.add(onClickListener);
    }

    public boolean addOnPositiveButtonClickListener(View.OnClickListener onClickListener) {
        return this.a.add(onClickListener);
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

    public final void f(MaterialButton materialButton) {
        n22 n22Var;
        Pair pair;
        if (materialButton == null || this.e == null || this.f == null) {
            return;
        }
        n22 n22Var2 = this.i;
        if (n22Var2 != null) {
            n22Var2.d();
        }
        int i = this.t;
        TimePickerView timePickerView = this.e;
        ViewStub viewStub = this.f;
        if (i == 0) {
            e eVar = this.g;
            e eVar2 = eVar;
            if (eVar == null) {
                eVar2 = new e(timePickerView, this.u);
            }
            this.g = eVar2;
            n22Var = eVar2;
        } else {
            g gVar = this.h;
            if (gVar == null) {
                g gVar2 = new g((LinearLayout) viewStub.inflate(), this.u);
                this.h = gVar2;
                gVar = gVar2;
            }
            gVar.e.setChecked(false);
            gVar.f.setChecked(false);
            n22Var = this.h;
        }
        this.i = n22Var;
        n22Var.b();
        this.i.invalidate();
        int i2 = this.t;
        if (i2 == 0) {
            pair = new Pair(Integer.valueOf(this.j), Integer.valueOf(qh1.material_timepicker_text_input_mode_description));
        } else {
            if (i2 != 1) {
                jj1.h(b2.j(i2, "no icon for mode: "));
                return;
            }
            pair = new Pair(Integer.valueOf(this.k), Integer.valueOf(qh1.material_timepicker_clock_mode_description));
        }
        materialButton.setIconResource(((Integer) pair.first).intValue());
        materialButton.setContentDescription(getResources().getString(((Integer) pair.second).intValue()));
        materialButton.sendAccessibilityEvent(4);
    }

    public int getHour() {
        return this.u.d % 24;
    }

    public int getInputMode() {
        return this.t;
    }

    public int getMinute() {
        return this.u.e;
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
        if (bundle == null) {
            return;
        }
        j22 j22Var = (j22) bundle.getParcelable("TIME_PICKER_TIME_MODEL");
        this.u = j22Var;
        if (j22Var == null) {
            j22Var = new j22(0);
            this.u = j22Var;
        }
        this.t = bundle.getInt("TIME_PICKER_INPUT_MODE", j22Var.c != 1 ? 0 : 1);
        this.l = bundle.getInt("TIME_PICKER_TITLE_RES", 0);
        this.m = bundle.getCharSequence("TIME_PICKER_TITLE_TEXT");
        this.n = bundle.getInt("TIME_PICKER_POSITIVE_BUTTON_TEXT_RES", 0);
        this.o = bundle.getCharSequence("TIME_PICKER_POSITIVE_BUTTON_TEXT");
        this.p = bundle.getInt("TIME_PICKER_NEGATIVE_BUTTON_TEXT_RES", 0);
        this.q = bundle.getCharSequence("TIME_PICKER_NEGATIVE_BUTTON_TEXT");
        this.v = bundle.getInt("TIME_PICKER_OVERRIDE_THEME_RES_ID", 0);
    }

    @Override // androidx.fragment.app.DialogFragment
    public final Dialog onCreateDialog(Bundle bundle) {
        Context contextRequireContext = requireContext();
        int i = this.v;
        if (i == 0) {
            TypedValue typedValueA = bw0.a(requireContext(), nf1.materialTimePickerTheme);
            i = typedValueA == null ? 0 : typedValueA.data;
        }
        Dialog dialog = new Dialog(contextRequireContext, i);
        Context context = dialog.getContext();
        int i2 = nf1.materialTimePickerStyle;
        int i3 = uh1.Widget_MaterialComponents_TimePicker;
        MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable(context, null, i2, i3);
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(null, di1.MaterialTimePicker, i2, i3);
        this.k = typedArrayObtainStyledAttributes.getResourceId(di1.MaterialTimePicker_clockIcon, 0);
        this.j = typedArrayObtainStyledAttributes.getResourceId(di1.MaterialTimePicker_keyboardIcon, 0);
        int color = typedArrayObtainStyledAttributes.getColor(di1.MaterialTimePicker_backgroundTint, 0);
        typedArrayObtainStyledAttributes.recycle();
        materialShapeDrawable.initializeElevationOverlay(context);
        materialShapeDrawable.setFillColor(ColorStateList.valueOf(color));
        Window window = dialog.getWindow();
        window.setBackgroundDrawable(materialShapeDrawable);
        window.requestFeature(1);
        window.setLayout(-2, -2);
        materialShapeDrawable.setElevation(ViewCompat.getElevation(window.getDecorView()));
        return dialog;
    }

    @Override // androidx.fragment.app.Fragment
    public final View onCreateView(LayoutInflater layoutInflater, ViewGroup viewGroup, Bundle bundle) {
        ViewGroup viewGroup2 = (ViewGroup) layoutInflater.inflate(hh1.material_timepicker_dialog, viewGroup);
        TimePickerView timePickerView = (TimePickerView) viewGroup2.findViewById(pg1.material_timepicker_view);
        this.e = timePickerView;
        timePickerView.setOnDoubleTapListener(this);
        this.f = (ViewStub) viewGroup2.findViewById(pg1.material_textinput_timepicker);
        this.r = (MaterialButton) viewGroup2.findViewById(pg1.material_timepicker_mode_button);
        TextView textView = (TextView) viewGroup2.findViewById(pg1.header_title);
        int i = this.l;
        if (i != 0) {
            textView.setText(i);
        } else if (!TextUtils.isEmpty(this.m)) {
            textView.setText(this.m);
        }
        f(this.r);
        Button button = (Button) viewGroup2.findViewById(pg1.material_timepicker_ok_button);
        button.setOnClickListener(new sx0(this, (byte) 0));
        int i2 = this.n;
        if (i2 != 0) {
            button.setText(i2);
        } else if (!TextUtils.isEmpty(this.o)) {
            button.setText(this.o);
        }
        Button button2 = (Button) viewGroup2.findViewById(pg1.material_timepicker_cancel_button);
        this.s = button2;
        button2.setOnClickListener(new sx0(this, (byte) 1));
        int i3 = this.p;
        if (i3 != 0) {
            this.s.setText(i3);
        } else if (!TextUtils.isEmpty(this.q)) {
            this.s.setText(this.q);
        }
        Button button3 = this.s;
        if (button3 != null) {
            button3.setVisibility(isCancelable() ? 0 : 8);
        }
        this.r.setOnClickListener(new sx0(this, (byte) 2));
        return viewGroup2;
    }

    @Override // androidx.fragment.app.DialogFragment, androidx.fragment.app.Fragment
    public final void onDestroyView() {
        super.onDestroyView();
        this.i = null;
        this.g = null;
        this.h = null;
        TimePickerView timePickerView = this.e;
        if (timePickerView != null) {
            timePickerView.setOnDoubleTapListener(null);
            this.e = null;
        }
    }

    @Override // androidx.fragment.app.DialogFragment, android.content.DialogInterface.OnDismissListener
    public final void onDismiss(DialogInterface dialogInterface) {
        Iterator it = this.d.iterator();
        while (it.hasNext()) {
            ((DialogInterface.OnDismissListener) it.next()).onDismiss(dialogInterface);
        }
        super.onDismiss(dialogInterface);
    }

    @Override // defpackage.r22
    public void onDoubleTap() {
        this.t = 1;
        f(this.r);
        this.h.a();
    }

    @Override // androidx.fragment.app.DialogFragment, androidx.fragment.app.Fragment
    public final void onSaveInstanceState(Bundle bundle) {
        super.onSaveInstanceState(bundle);
        bundle.putParcelable("TIME_PICKER_TIME_MODEL", this.u);
        bundle.putInt("TIME_PICKER_INPUT_MODE", this.t);
        bundle.putInt("TIME_PICKER_TITLE_RES", this.l);
        bundle.putCharSequence("TIME_PICKER_TITLE_TEXT", this.m);
        bundle.putInt("TIME_PICKER_POSITIVE_BUTTON_TEXT_RES", this.n);
        bundle.putCharSequence("TIME_PICKER_POSITIVE_BUTTON_TEXT", this.o);
        bundle.putInt("TIME_PICKER_NEGATIVE_BUTTON_TEXT_RES", this.p);
        bundle.putCharSequence("TIME_PICKER_NEGATIVE_BUTTON_TEXT", this.q);
        bundle.putInt("TIME_PICKER_OVERRIDE_THEME_RES_ID", this.v);
    }

    @Override // androidx.fragment.app.Fragment
    public final void onViewCreated(View view, Bundle bundle) {
        super.onViewCreated(view, bundle);
        if (this.i instanceof g) {
            view.postDelayed(new k2(this, (byte) 19), 100L);
        }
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

    public boolean removeOnPositiveButtonClickListener(View.OnClickListener onClickListener) {
        return this.a.remove(onClickListener);
    }

    @Override // androidx.fragment.app.DialogFragment
    public final void setCancelable(boolean z) {
        super.setCancelable(z);
        Button button = this.s;
        if (button != null) {
            button.setVisibility(isCancelable() ? 0 : 8);
        }
    }

    public void setHour(int i) {
        this.u.c(i);
        n22 n22Var = this.i;
        if (n22Var != null) {
            n22Var.invalidate();
        }
    }

    public void setMinute(int i) {
        this.u.d(i);
        n22 n22Var = this.i;
        if (n22Var != null) {
            n22Var.invalidate();
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Integer b;
        public CharSequence d;
        public CharSequence f;
        public CharSequence h;
        public j22 a = new j22(0);
        public int c = 0;
        public int e = 0;
        public int g = 0;
        public int i = 0;

        public MaterialTimePicker build() {
            MaterialTimePicker materialTimePicker = new MaterialTimePicker();
            Bundle bundle = new Bundle();
            bundle.putParcelable("TIME_PICKER_TIME_MODEL", this.a);
            Integer num = this.b;
            if (num != null) {
                bundle.putInt("TIME_PICKER_INPUT_MODE", num.intValue());
            }
            bundle.putInt("TIME_PICKER_TITLE_RES", this.c);
            CharSequence charSequence = this.d;
            if (charSequence != null) {
                bundle.putCharSequence("TIME_PICKER_TITLE_TEXT", charSequence);
            }
            bundle.putInt("TIME_PICKER_POSITIVE_BUTTON_TEXT_RES", this.e);
            CharSequence charSequence2 = this.f;
            if (charSequence2 != null) {
                bundle.putCharSequence("TIME_PICKER_POSITIVE_BUTTON_TEXT", charSequence2);
            }
            bundle.putInt("TIME_PICKER_NEGATIVE_BUTTON_TEXT_RES", this.g);
            CharSequence charSequence3 = this.h;
            if (charSequence3 != null) {
                bundle.putCharSequence("TIME_PICKER_NEGATIVE_BUTTON_TEXT", charSequence3);
            }
            bundle.putInt("TIME_PICKER_OVERRIDE_THEME_RES_ID", this.i);
            materialTimePicker.setArguments(bundle);
            return materialTimePicker;
        }

        public Builder setHour(int i) {
            j22 j22Var = this.a;
            j22Var.getClass();
            j22Var.g = i >= 12 ? 1 : 0;
            j22Var.d = i;
            return this;
        }

        public Builder setInputMode(int i) {
            this.b = Integer.valueOf(i);
            return this;
        }

        public Builder setMinute(int i) {
            this.a.d(i);
            return this;
        }

        public Builder setNegativeButtonText(int i) {
            this.g = i;
            return this;
        }

        public Builder setPositiveButtonText(int i) {
            this.e = i;
            return this;
        }

        public Builder setTheme(int i) {
            this.i = i;
            return this;
        }

        public Builder setTimeFormat(int i) {
            j22 j22Var = this.a;
            int i2 = j22Var.d;
            int i3 = j22Var.e;
            j22 j22Var2 = new j22(i);
            this.a = j22Var2;
            j22Var2.d(i3);
            j22 j22Var3 = this.a;
            j22Var3.getClass();
            j22Var3.g = i2 >= 12 ? 1 : 0;
            j22Var3.d = i2;
            return this;
        }

        public Builder setTitleText(int i) {
            this.c = i;
            return this;
        }

        public Builder setNegativeButtonText(CharSequence charSequence) {
            this.h = charSequence;
            return this;
        }

        public Builder setPositiveButtonText(CharSequence charSequence) {
            this.f = charSequence;
            return this;
        }

        public Builder setTitleText(CharSequence charSequence) {
            this.d = charSequence;
            return this;
        }
    }
}
