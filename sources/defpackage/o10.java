package defpackage;

import android.animation.TimeInterpolator;
import android.animation.ValueAnimator;
import android.content.Context;
import android.graphics.drawable.Drawable;
import android.view.View;
import android.view.accessibility.AccessibilityEvent;
import android.view.accessibility.AccessibilityManager;
import android.widget.AutoCompleteTextView;
import android.widget.EditText;
import android.widget.Spinner;
import androidx.core.view.ViewCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import com.google.android.material.textfield.TextInputLayout;
import com.google.android.material.textfield.b;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o10 extends m50 {
    public final int e;
    public final int f;
    public final TimeInterpolator g;
    public AutoCompleteTextView h;
    public final on i;
    public final qn j;
    public final o2 k;
    public boolean l;
    public boolean m;
    public boolean n;
    public long o;
    public AccessibilityManager p;
    public ValueAnimator q;
    public ValueAnimator r;

    public o10(b bVar) {
        super(bVar);
        this.i = new on(this, (byte) 1);
        this.j = new qn(this, (byte) 2);
        this.k = new o2(this, (byte) 8);
        this.o = hu0.MAX_VALUE;
        Context context = bVar.getContext();
        int i = nf1.motionDurationShort3;
        this.f = bw0.c(context, i, 67);
        this.e = bw0.c(bVar.getContext(), i, 50);
        this.g = b43.v(bVar.getContext(), nf1.motionEasingLinearInterpolator, k7.LINEAR_INTERPOLATOR);
    }

    @Override // defpackage.m50
    public final void a() {
        if (this.p.isTouchExplorationEnabled() && this.h.getInputType() != 0 && !this.d.hasFocus()) {
            this.h.dismissDropDown();
        }
        this.h.post(new k2(this, (byte) 14));
    }

    @Override // defpackage.m50
    public final int c() {
        return qh1.exposed_dropdown_menu_content_description;
    }

    @Override // defpackage.m50
    public final int d() {
        return fg1.mtrl_dropdown_arrow;
    }

    @Override // defpackage.m50
    public final View.OnFocusChangeListener e() {
        return this.j;
    }

    @Override // defpackage.m50
    public final View.OnClickListener f() {
        return this.i;
    }

    @Override // defpackage.m50
    public final o2 h() {
        return this.k;
    }

    @Override // defpackage.m50
    public final boolean i(int i) {
        return i != 0;
    }

    @Override // defpackage.m50
    public final boolean k() {
        return this.n;
    }

    @Override // defpackage.m50
    public final void l(EditText editText) {
        if (!(editText instanceof AutoCompleteTextView)) {
            t31.b("EditText needs to be an AutoCompleteTextView if an Exposed Dropdown Menu is being used.");
            return;
        }
        AutoCompleteTextView autoCompleteTextView = (AutoCompleteTextView) editText;
        this.h = autoCompleteTextView;
        autoCompleteTextView.setOnTouchListener(new m10(this, (byte) 0));
        this.h.setOnDismissListener(new AutoCompleteTextView.OnDismissListener() { // from class: n10
            @Override // android.widget.AutoCompleteTextView.OnDismissListener
            public final void onDismiss() {
                o10 o10Var = this.a;
                o10Var.m = true;
                o10Var.o = System.currentTimeMillis();
                o10Var.s(false);
            }
        });
        this.h.setThreshold(0);
        TextInputLayout textInputLayout = this.a;
        textInputLayout.setErrorIconDrawable((Drawable) null);
        if (editText.getInputType() == 0 && this.p.isTouchExplorationEnabled()) {
            ViewCompat.setImportantForAccessibility(this.d, 2);
        }
        textInputLayout.setEndIconVisible(true);
    }

    @Override // defpackage.m50
    public final void m(AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        if (this.h.getInputType() == 0) {
            accessibilityNodeInfoCompat.setClassName(Spinner.class.getName());
        }
        if (accessibilityNodeInfoCompat.isShowingHintText()) {
            accessibilityNodeInfoCompat.setHintText(null);
        }
    }

    @Override // defpackage.m50
    public final void n(AccessibilityEvent accessibilityEvent) {
        if (this.p.isEnabled() && this.h.getInputType() == 0) {
            boolean z = (accessibilityEvent.getEventType() == 32768 || accessibilityEvent.getEventType() == 8) && this.n && !this.h.isPopupShowing();
            if (accessibilityEvent.getEventType() == 1 || z) {
                t();
                this.m = true;
                this.o = System.currentTimeMillis();
            }
        }
    }

    @Override // defpackage.m50
    public final void q() {
        ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(qf.HUE_RED, 1.0f);
        TimeInterpolator timeInterpolator = this.g;
        valueAnimatorOfFloat.setInterpolator(timeInterpolator);
        valueAnimatorOfFloat.setDuration(this.f);
        byte b = 1;
        valueAnimatorOfFloat.addUpdateListener(new b10(this, b));
        this.r = valueAnimatorOfFloat;
        ValueAnimator valueAnimatorOfFloat2 = ValueAnimator.ofFloat(1.0f, qf.HUE_RED);
        valueAnimatorOfFloat2.setInterpolator(timeInterpolator);
        valueAnimatorOfFloat2.setDuration(this.e);
        valueAnimatorOfFloat2.addUpdateListener(new b10(this, b));
        this.q = valueAnimatorOfFloat2;
        valueAnimatorOfFloat2.addListener(new kw0(this, (byte) 5));
        this.p = (AccessibilityManager) this.c.getSystemService("accessibility");
    }

    @Override // defpackage.m50
    public final void r() {
        AutoCompleteTextView autoCompleteTextView = this.h;
        if (autoCompleteTextView != null) {
            autoCompleteTextView.setOnTouchListener(null);
            this.h.setOnDismissListener(null);
        }
    }

    public final void s(boolean z) {
        if (this.n != z) {
            this.n = z;
            this.r.cancel();
            this.q.start();
        }
    }

    public final void t() {
        if (this.h == null) {
            return;
        }
        long jCurrentTimeMillis = System.currentTimeMillis() - this.o;
        if (jCurrentTimeMillis < 0 || jCurrentTimeMillis > 300) {
            this.m = false;
        }
        if (this.m) {
            this.m = false;
            return;
        }
        s(!this.n);
        boolean z = this.n;
        AutoCompleteTextView autoCompleteTextView = this.h;
        if (!z) {
            autoCompleteTextView.dismissDropDown();
        } else {
            autoCompleteTextView.requestFocus();
            this.h.showDropDown();
        }
    }
}
