package defpackage;

import android.R;
import android.content.Context;
import android.graphics.drawable.Drawable;
import android.text.TextUtils;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewParent;
import android.view.accessibility.AccessibilityEvent;
import android.view.accessibility.AccessibilityNodeInfo;
import android.widget.LinearLayout;
import androidx.appcompat.app.ActionBar;
import androidx.appcompat.widget.AppCompatImageView;
import androidx.appcompat.widget.AppCompatTextView;
import androidx.appcompat.widget.ScrollingTabContainerView;
import androidx.appcompat.widget.TooltipCompat;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nr1 extends LinearLayout {
    public ActionBar.Tab a;
    public AppCompatTextView b;
    public AppCompatImageView c;
    public View d;
    public final /* synthetic */ ScrollingTabContainerView e;

    /* JADX WARN: Illegal instructions before constructor call */
    public nr1(ScrollingTabContainerView scrollingTabContainerView, Context context, ActionBar.Tab tab, boolean z) {
        this.e = scrollingTabContainerView;
        int i = of1.actionBarTabStyle;
        super(context, null, i);
        int[] iArr = {R.attr.background};
        this.a = tab;
        a32 a32VarF = a32.f(context, null, iArr, i);
        if (a32VarF.b.hasValue(0)) {
            setBackgroundDrawable(a32VarF.b(0));
        }
        a32VarF.g();
        if (z) {
            setGravity(8388627);
        }
        a();
    }

    public final void a() {
        ActionBar.Tab tab = this.a;
        View customView = tab.getCustomView();
        if (customView != null) {
            ViewParent parent = customView.getParent();
            if (parent != this) {
                if (parent != null) {
                    ((ViewGroup) parent).removeView(customView);
                }
                addView(customView);
            }
            this.d = customView;
            AppCompatTextView appCompatTextView = this.b;
            if (appCompatTextView != null) {
                appCompatTextView.setVisibility(8);
            }
            AppCompatImageView appCompatImageView = this.c;
            if (appCompatImageView != null) {
                appCompatImageView.setVisibility(8);
                this.c.setImageDrawable(null);
                return;
            }
            return;
        }
        View view = this.d;
        if (view != null) {
            removeView(view);
            this.d = null;
        }
        Drawable icon = tab.getIcon();
        CharSequence text = tab.getText();
        AppCompatImageView appCompatImageView2 = this.c;
        if (icon != null) {
            if (appCompatImageView2 == null) {
                appCompatImageView2 = new AppCompatImageView(getContext());
                LinearLayout.LayoutParams layoutParams = new LinearLayout.LayoutParams(-2, -2);
                layoutParams.gravity = 16;
                appCompatImageView2.setLayoutParams(layoutParams);
                addView(appCompatImageView2, 0);
                this.c = appCompatImageView2;
            }
            appCompatImageView2.setImageDrawable(icon);
            this.c.setVisibility(0);
        } else if (appCompatImageView2 != null) {
            appCompatImageView2.setVisibility(8);
            this.c.setImageDrawable(null);
        }
        boolean zIsEmpty = TextUtils.isEmpty(text);
        AppCompatTextView appCompatTextView2 = this.b;
        if (!zIsEmpty) {
            if (appCompatTextView2 == null) {
                appCompatTextView2 = new AppCompatTextView(getContext(), null, of1.actionBarTabTextStyle);
                appCompatTextView2.setEllipsize(TextUtils.TruncateAt.END);
                LinearLayout.LayoutParams layoutParams2 = new LinearLayout.LayoutParams(-2, -2);
                layoutParams2.gravity = 16;
                appCompatTextView2.setLayoutParams(layoutParams2);
                addView(appCompatTextView2);
                this.b = appCompatTextView2;
            }
            appCompatTextView2.setText(text);
            this.b.setVisibility(0);
        } else if (appCompatTextView2 != null) {
            appCompatTextView2.setVisibility(8);
            this.b.setText((CharSequence) null);
        }
        AppCompatImageView appCompatImageView3 = this.c;
        if (appCompatImageView3 != null) {
            appCompatImageView3.setContentDescription(tab.getContentDescription());
        }
        TooltipCompat.setTooltipText(this, zIsEmpty ? tab.getContentDescription() : null);
    }

    @Override // android.view.View
    public final void onInitializeAccessibilityEvent(AccessibilityEvent accessibilityEvent) {
        super.onInitializeAccessibilityEvent(accessibilityEvent);
        accessibilityEvent.setClassName("androidx.appcompat.app.ActionBar$Tab");
    }

    @Override // android.view.View
    public final void onInitializeAccessibilityNodeInfo(AccessibilityNodeInfo accessibilityNodeInfo) {
        super.onInitializeAccessibilityNodeInfo(accessibilityNodeInfo);
        accessibilityNodeInfo.setClassName("androidx.appcompat.app.ActionBar$Tab");
    }

    @Override // android.widget.LinearLayout, android.view.View
    public final void onMeasure(int i, int i2) {
        super.onMeasure(i, i2);
        ScrollingTabContainerView scrollingTabContainerView = this.e;
        if (scrollingTabContainerView.f > 0) {
            int measuredWidth = getMeasuredWidth();
            int i3 = scrollingTabContainerView.f;
            if (measuredWidth > i3) {
                super.onMeasure(View.MeasureSpec.makeMeasureSpec(i3, BasicMeasure.EXACTLY), i2);
            }
        }
    }

    @Override // android.view.View
    public void setSelected(boolean z) {
        boolean z2 = isSelected() != z;
        super.setSelected(z);
        if (z2 && z) {
            sendAccessibilityEvent(4);
        }
    }
}
