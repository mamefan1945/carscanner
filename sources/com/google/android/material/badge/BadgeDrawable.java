package com.google.android.material.badge;

import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.Canvas;
import android.graphics.ColorFilter;
import android.graphics.Paint;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.text.TextPaint;
import android.text.TextUtils;
import android.util.Log;
import android.view.View;
import android.view.ViewGroup;
import android.widget.FrameLayout;
import androidx.core.view.ViewCompat;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.shape.ShapeAppearanceModel;
import defpackage.ae;
import defpackage.be;
import defpackage.ce;
import defpackage.de;
import defpackage.jj1;
import defpackage.k12;
import defpackage.k7;
import defpackage.nf1;
import defpackage.pg1;
import defpackage.qf;
import defpackage.qh1;
import defpackage.r12;
import defpackage.s12;
import defpackage.uh1;
import defpackage.y12;
import java.lang.ref.WeakReference;
import java.text.NumberFormat;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BadgeDrawable extends Drawable implements r12 {
    public static final int BADGE_CONTENT_NOT_TRUNCATED = -2;

    @Deprecated
    public static final int BOTTOM_END = 8388693;

    @Deprecated
    public static final int BOTTOM_START = 8388691;
    public static final int TOP_END = 8388661;
    public static final int TOP_START = 8388659;
    public static final int n = uh1.Widget_MaterialComponents_Badge;
    public static final int o = nf1.badgeStyle;
    public final WeakReference a;
    public final MaterialShapeDrawable b;
    public final s12 c;
    public final Rect d;
    public final ce e;
    public float f;
    public float g;
    public int h;
    public float i;
    public float j;
    public float k;
    public WeakReference l;
    public WeakReference m;

    public BadgeDrawable(Context context, int i, be beVar) {
        this.a = new WeakReference(context);
        y12.c(context, y12.b, "Theme.MaterialComponents");
        this.d = new Rect();
        s12 s12Var = new s12(this);
        this.c = s12Var;
        Paint.Align align = Paint.Align.CENTER;
        TextPaint textPaint = s12Var.a;
        textPaint.setTextAlign(align);
        ce ceVar = new ce(context, i, beVar);
        this.e = ceVar;
        boolean zC = c();
        be beVar2 = ceVar.b;
        MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable(ShapeAppearanceModel.builder(context, zC ? beVar2.g.intValue() : beVar2.e.intValue(), c() ? beVar2.h.intValue() : beVar2.f.intValue()).build());
        this.b = materialShapeDrawable;
        f();
        g();
        i();
        d();
        textPaint.setAlpha(getAlpha());
        invalidateSelf();
        ColorStateList colorStateListValueOf = ColorStateList.valueOf(beVar2.b.intValue());
        if (materialShapeDrawable.getFillColor() != colorStateListValueOf) {
            materialShapeDrawable.setFillColor(colorStateListValueOf);
            invalidateSelf();
        }
        h();
        e();
        k();
        j();
    }

    public static BadgeDrawable create(Context context) {
        return new BadgeDrawable(context, 0, null);
    }

    public static BadgeDrawable createFromResource(Context context, int i) {
        return new BadgeDrawable(context, i, null);
    }

    public final void a(View view) {
        float y;
        float x;
        float height;
        float width;
        View customBadgeParent = getCustomBadgeParent();
        if (customBadgeParent != null) {
            FrameLayout customBadgeParent2 = getCustomBadgeParent();
            if (customBadgeParent2 == null || customBadgeParent2.getId() != pg1.mtrl_anchor_parent) {
                y = 0.0f;
                x = 0.0f;
            } else {
                if (!(customBadgeParent.getParent() instanceof View)) {
                    return;
                }
                y = customBadgeParent.getY();
                x = customBadgeParent.getX();
                customBadgeParent = (View) customBadgeParent.getParent();
            }
        } else {
            if (!(view.getParent() instanceof View)) {
                return;
            }
            float y2 = view.getY();
            x = view.getX();
            customBadgeParent = (View) view.getParent();
            y = y2;
        }
        float y3 = customBadgeParent.getY() + (this.g - this.k) + y;
        float x2 = customBadgeParent.getX() + (this.f - this.j) + x;
        if (customBadgeParent.getParent() instanceof View) {
            height = ((this.g + this.k) - (((View) customBadgeParent.getParent()).getHeight() - customBadgeParent.getY())) + y;
        } else {
            height = 0.0f;
        }
        if (customBadgeParent.getParent() instanceof View) {
            width = ((this.f + this.j) - (((View) customBadgeParent.getParent()).getWidth() - customBadgeParent.getX())) + x;
        } else {
            width = 0.0f;
        }
        if (y3 < qf.HUE_RED) {
            this.g = Math.abs(y3) + this.g;
        }
        if (x2 < qf.HUE_RED) {
            this.f = Math.abs(x2) + this.f;
        }
        if (height > qf.HUE_RED) {
            this.g -= Math.abs(height);
        }
        if (width > qf.HUE_RED) {
            this.f -= Math.abs(width);
        }
    }

    public final String b() {
        boolean zHasText = hasText();
        WeakReference weakReference = this.a;
        if (!zHasText) {
            if (!hasNumber()) {
                return null;
            }
            int i = this.h;
            ce ceVar = this.e;
            if (i == -2 || getNumber() <= this.h) {
                return NumberFormat.getInstance(ceVar.b.n).format(getNumber());
            }
            Context context = (Context) weakReference.get();
            return context == null ? "" : String.format(ceVar.b.n, context.getString(qh1.mtrl_exceed_max_badge_number_suffix), Integer.valueOf(this.h), "+");
        }
        String text = getText();
        int maxCharacterCount = getMaxCharacterCount();
        if (maxCharacterCount == -2 || text == null || text.length() <= maxCharacterCount) {
            return text;
        }
        Context context2 = (Context) weakReference.get();
        if (context2 == null) {
            return "";
        }
        return String.format(context2.getString(qh1.m3_exceed_max_badge_text_suffix), text.substring(0, maxCharacterCount - 1), "…");
    }

    public final boolean c() {
        return hasText() || hasNumber();
    }

    public void clearNumber() {
        ce ceVar = this.e;
        be beVar = ceVar.b;
        if (beVar.k != -1) {
            ceVar.a.k = -1;
            beVar.k = -1;
            if (hasText()) {
                return;
            }
            d();
        }
    }

    public void clearText() {
        ce ceVar = this.e;
        be beVar = ceVar.b;
        if (beVar.j != null) {
            ceVar.a.j = null;
            beVar.j = null;
            d();
        }
    }

    public final void d() {
        this.c.e = true;
        f();
        k();
        invalidateSelf();
    }

    @Override // android.graphics.drawable.Drawable
    public void draw(Canvas canvas) {
        String strB;
        if (getBounds().isEmpty() || getAlpha() == 0 || !isVisible()) {
            return;
        }
        this.b.draw(canvas);
        if (!c() || (strB = b()) == null) {
            return;
        }
        Rect rect = new Rect();
        s12 s12Var = this.c;
        s12Var.a.getTextBounds(strB, 0, strB.length(), rect);
        float fExactCenterY = this.g - rect.exactCenterY();
        canvas.drawText(strB, this.f, rect.bottom <= 0 ? (int) fExactCenterY : Math.round(fExactCenterY), s12Var.a);
    }

    public final void e() {
        WeakReference weakReference = this.l;
        if (weakReference == null || weakReference.get() == null) {
            return;
        }
        View view = (View) this.l.get();
        WeakReference weakReference2 = this.m;
        updateBadgeCoordinates(view, weakReference2 != null ? (FrameLayout) weakReference2.get() : null);
    }

    public final void f() {
        Context context = (Context) this.a.get();
        if (context == null) {
            return;
        }
        boolean zC = c();
        ce ceVar = this.e;
        this.b.setShapeAppearanceModel(ShapeAppearanceModel.builder(context, zC ? ceVar.b.g.intValue() : ceVar.b.e.intValue(), c() ? ceVar.b.h.intValue() : ceVar.b.f.intValue()).build());
        invalidateSelf();
    }

    public final void g() {
        Context context = (Context) this.a.get();
        if (context == null) {
            return;
        }
        k12 k12Var = new k12(context, this.e.b.d.intValue());
        s12 s12Var = this.c;
        if (s12Var.g == k12Var) {
            return;
        }
        s12Var.c(k12Var, context);
        h();
        k();
        invalidateSelf();
    }

    @Override // android.graphics.drawable.Drawable
    public final int getAlpha() {
        return this.e.b.i;
    }

    public int getBackgroundColor() {
        return this.b.getFillColor().getDefaultColor();
    }

    public int getBadgeGravity() {
        return this.e.b.s.intValue();
    }

    public Locale getBadgeNumberLocale() {
        return this.e.b.n;
    }

    public int getBadgeTextColor() {
        return this.c.a.getColor();
    }

    public CharSequence getContentDescription() {
        Context context;
        if (!isVisible()) {
            return null;
        }
        boolean zHasText = hasText();
        ce ceVar = this.e;
        if (zHasText) {
            CharSequence charSequence = ceVar.b.o;
            return charSequence != null ? charSequence : getText();
        }
        if (!hasNumber()) {
            return ceVar.b.p;
        }
        be beVar = ceVar.b;
        if (beVar.q == 0 || (context = (Context) this.a.get()) == null) {
            return null;
        }
        if (this.h != -2) {
            int number = getNumber();
            int i = this.h;
            if (number > i) {
                return context.getString(beVar.r, Integer.valueOf(i));
            }
        }
        return context.getResources().getQuantityString(beVar.q, getNumber(), Integer.valueOf(getNumber()));
    }

    public FrameLayout getCustomBadgeParent() {
        WeakReference weakReference = this.m;
        if (weakReference != null) {
            return (FrameLayout) weakReference.get();
        }
        return null;
    }

    public int getHorizontalOffset() {
        return this.e.b.w.intValue();
    }

    public int getHorizontalOffsetWithText() {
        return this.e.b.y.intValue();
    }

    public int getHorizontalOffsetWithoutText() {
        return this.e.b.w.intValue();
    }

    public int getHorizontalPadding() {
        return this.e.b.u.intValue();
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicHeight() {
        return this.d.height();
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicWidth() {
        return this.d.width();
    }

    public int getLargeFontVerticalOffsetAdjustment() {
        return this.e.b.C.intValue();
    }

    public int getMaxCharacterCount() {
        return this.e.b.l;
    }

    public int getMaxNumber() {
        return this.e.b.m;
    }

    public int getNumber() {
        int i = this.e.b.k;
        if (i != -1) {
            return i;
        }
        return 0;
    }

    @Override // android.graphics.drawable.Drawable
    public int getOpacity() {
        return -3;
    }

    public String getText() {
        return this.e.b.j;
    }

    public int getVerticalOffset() {
        return this.e.b.x.intValue();
    }

    public int getVerticalOffsetWithText() {
        return this.e.b.z.intValue();
    }

    public int getVerticalOffsetWithoutText() {
        return this.e.b.x.intValue();
    }

    public int getVerticalPadding() {
        return this.e.b.v.intValue();
    }

    public final void h() {
        this.c.a.setColor(this.e.b.c.intValue());
        invalidateSelf();
    }

    public boolean hasNumber() {
        be beVar = this.e.b;
        return beVar.j == null && beVar.k != -1;
    }

    public boolean hasText() {
        return this.e.b.j != null;
    }

    public final void i() {
        if (getMaxCharacterCount() != -2) {
            this.h = ((int) Math.pow(10.0d, ((double) getMaxCharacterCount()) - 1.0d)) - 1;
        } else {
            this.h = getMaxNumber();
        }
        this.c.e = true;
        k();
        invalidateSelf();
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean isStateful() {
        return false;
    }

    public final void j() {
        boolean zBooleanValue = this.e.b.t.booleanValue();
        setVisible(zBooleanValue, false);
        if (!de.USE_COMPAT_PARENT || getCustomBadgeParent() == null || zBooleanValue) {
            return;
        }
        ((ViewGroup) getCustomBadgeParent().getParent()).invalidate();
    }

    public final void k() {
        WeakReference weakReference = this.a;
        Context context = (Context) weakReference.get();
        WeakReference weakReference2 = this.l;
        View view = weakReference2 != null ? (View) weakReference2.get() : null;
        if (context == null || view == null) {
            return;
        }
        Rect rect = new Rect();
        Rect rect2 = this.d;
        rect.set(rect2);
        Rect rect3 = new Rect();
        view.getDrawingRect(rect3);
        WeakReference weakReference3 = this.m;
        ViewGroup viewGroup = weakReference3 != null ? (ViewGroup) weakReference3.get() : null;
        if (viewGroup != null || de.USE_COMPAT_PARENT) {
            if (viewGroup == null) {
                viewGroup = (ViewGroup) view.getParent();
            }
            viewGroup.offsetDescendantRectToMyCoords(view, rect3);
        }
        boolean zC = c();
        ce ceVar = this.e;
        float f = zC ? ceVar.d : ceVar.c;
        this.i = f;
        if (f != -1.0f) {
            this.j = f;
            this.k = f;
        } else {
            this.j = Math.round((c() ? ceVar.g : ceVar.e) / 2.0f);
            this.k = Math.round((c() ? ceVar.h : ceVar.f) / 2.0f);
        }
        if (c()) {
            String strB = b();
            float f2 = this.j;
            s12 s12Var = this.c;
            this.j = Math.max(f2, (s12Var.a(strB) / 2.0f) + ceVar.b.u.intValue());
            float f3 = this.k;
            if (s12Var.e) {
                s12Var.b(strB);
            }
            float fMax = Math.max(f3, (s12Var.d / 2.0f) + ceVar.b.v.intValue());
            this.k = fMax;
            this.j = Math.max(this.j, fMax);
        }
        be beVar = ceVar.b;
        be beVar2 = ceVar.b;
        int iIntValue = beVar.x.intValue();
        int i = ceVar.k;
        if (c()) {
            iIntValue = beVar2.z.intValue();
            Context context2 = (Context) weakReference.get();
            if (context2 != null) {
                iIntValue = k7.c(k7.b(qf.HUE_RED, 1.0f, 0.3f, 1.0f, context2.getResources().getConfiguration().fontScale - 1.0f), iIntValue, iIntValue - beVar2.C.intValue());
            }
        }
        if (i == 0) {
            iIntValue -= Math.round(this.k);
        }
        int iIntValue2 = beVar2.B.intValue() + iIntValue;
        int iIntValue3 = beVar2.s.intValue();
        if (iIntValue3 == 8388691 || iIntValue3 == 8388693) {
            this.g = rect3.bottom - iIntValue2;
        } else {
            this.g = rect3.top + iIntValue2;
        }
        int iIntValue4 = c() ? beVar2.y.intValue() : beVar2.w.intValue();
        if (i == 1) {
            iIntValue4 += c() ? ceVar.j : ceVar.i;
        }
        int iIntValue5 = beVar2.A.intValue() + iIntValue4;
        int iIntValue6 = beVar2.s.intValue();
        if (iIntValue6 == 8388659 || iIntValue6 == 8388691) {
            this.f = ViewCompat.getLayoutDirection(view) == 0 ? (rect3.left - this.j) + iIntValue5 : (rect3.right + this.j) - iIntValue5;
        } else {
            this.f = ViewCompat.getLayoutDirection(view) == 0 ? (rect3.right + this.j) - iIntValue5 : (rect3.left - this.j) + iIntValue5;
        }
        if (beVar2.D.booleanValue()) {
            a(view);
        }
        float f4 = this.f;
        float f5 = this.g;
        float f6 = this.j;
        float f7 = this.k;
        rect2.set((int) (f4 - f6), (int) (f5 - f7), (int) (f4 + f6), (int) (f5 + f7));
        float f8 = this.i;
        MaterialShapeDrawable materialShapeDrawable = this.b;
        if (f8 != -1.0f) {
            materialShapeDrawable.setCornerSize(f8);
        }
        if (rect.equals(rect2)) {
            return;
        }
        materialShapeDrawable.setBounds(rect2);
    }

    @Override // android.graphics.drawable.Drawable, defpackage.r12
    public boolean onStateChange(int[] iArr) {
        return super.onStateChange(iArr);
    }

    @Override // defpackage.r12
    public void onTextSizeChange() {
        invalidateSelf();
    }

    @Override // android.graphics.drawable.Drawable
    public void setAlpha(int i) {
        ce ceVar = this.e;
        ceVar.a.i = i;
        ceVar.b.i = i;
        this.c.a.setAlpha(getAlpha());
        invalidateSelf();
    }

    public void setAutoAdjustToWithinGrandparentBounds(boolean z) {
        ce ceVar = this.e;
        if (ceVar.b.D.booleanValue() == z) {
            return;
        }
        ceVar.a.D = Boolean.valueOf(z);
        ceVar.b.D = Boolean.valueOf(z);
        WeakReference weakReference = this.l;
        if (weakReference == null || weakReference.get() == null) {
            return;
        }
        a((View) this.l.get());
    }

    public void setBackgroundColor(int i) {
        ce ceVar = this.e;
        ceVar.a.b = Integer.valueOf(i);
        ceVar.b.b = Integer.valueOf(i);
        ColorStateList colorStateListValueOf = ColorStateList.valueOf(ceVar.b.b.intValue());
        MaterialShapeDrawable materialShapeDrawable = this.b;
        if (materialShapeDrawable.getFillColor() != colorStateListValueOf) {
            materialShapeDrawable.setFillColor(colorStateListValueOf);
            invalidateSelf();
        }
    }

    public void setBadgeGravity(int i) {
        if (i == 8388691 || i == 8388693) {
            Log.w("Badge", "Bottom badge gravities are deprecated; please use a top gravity instead.");
        }
        ce ceVar = this.e;
        if (ceVar.b.s.intValue() != i) {
            ceVar.a.s = Integer.valueOf(i);
            ceVar.b.s = Integer.valueOf(i);
            e();
        }
    }

    public void setBadgeNumberLocale(Locale locale) {
        ce ceVar = this.e;
        if (locale.equals(ceVar.b.n)) {
            return;
        }
        ceVar.a.n = locale;
        ceVar.b.n = locale;
        invalidateSelf();
    }

    public void setBadgeTextColor(int i) {
        if (this.c.a.getColor() != i) {
            ce ceVar = this.e;
            ceVar.a.c = Integer.valueOf(i);
            ceVar.b.c = Integer.valueOf(i);
            h();
        }
    }

    public void setBadgeWithTextShapeAppearance(int i) {
        ce ceVar = this.e;
        ceVar.a.g = Integer.valueOf(i);
        ceVar.b.g = Integer.valueOf(i);
        f();
    }

    public void setBadgeWithTextShapeAppearanceOverlay(int i) {
        ce ceVar = this.e;
        ceVar.a.h = Integer.valueOf(i);
        ceVar.b.h = Integer.valueOf(i);
        f();
    }

    public void setBadgeWithoutTextShapeAppearance(int i) {
        ce ceVar = this.e;
        ceVar.a.e = Integer.valueOf(i);
        ceVar.b.e = Integer.valueOf(i);
        f();
    }

    public void setBadgeWithoutTextShapeAppearanceOverlay(int i) {
        ce ceVar = this.e;
        ceVar.a.f = Integer.valueOf(i);
        ceVar.b.f = Integer.valueOf(i);
        f();
    }

    public void setContentDescriptionExceedsMaxBadgeNumberStringResource(int i) {
        ce ceVar = this.e;
        ceVar.a.r = i;
        ceVar.b.r = i;
    }

    public void setContentDescriptionForText(CharSequence charSequence) {
        ce ceVar = this.e;
        ceVar.a.o = charSequence;
        ceVar.b.o = charSequence;
    }

    public void setContentDescriptionNumberless(CharSequence charSequence) {
        ce ceVar = this.e;
        ceVar.a.p = charSequence;
        ceVar.b.p = charSequence;
    }

    public void setContentDescriptionQuantityStringsResource(int i) {
        ce ceVar = this.e;
        ceVar.a.q = i;
        ceVar.b.q = i;
    }

    public void setHorizontalOffset(int i) {
        setHorizontalOffsetWithoutText(i);
        setHorizontalOffsetWithText(i);
    }

    public void setHorizontalOffsetWithText(int i) {
        ce ceVar = this.e;
        ceVar.a.y = Integer.valueOf(i);
        ceVar.b.y = Integer.valueOf(i);
        k();
    }

    public void setHorizontalOffsetWithoutText(int i) {
        ce ceVar = this.e;
        ceVar.a.w = Integer.valueOf(i);
        ceVar.b.w = Integer.valueOf(i);
        k();
    }

    public void setHorizontalPadding(int i) {
        ce ceVar = this.e;
        if (i != ceVar.b.u.intValue()) {
            ceVar.a.u = Integer.valueOf(i);
            ceVar.b.u = Integer.valueOf(i);
            k();
        }
    }

    public void setLargeFontVerticalOffsetAdjustment(int i) {
        ce ceVar = this.e;
        ceVar.a.C = Integer.valueOf(i);
        ceVar.b.C = Integer.valueOf(i);
        k();
    }

    public void setMaxCharacterCount(int i) {
        ce ceVar = this.e;
        be beVar = ceVar.b;
        if (beVar.l != i) {
            ceVar.a.l = i;
            beVar.l = i;
            i();
        }
    }

    public void setMaxNumber(int i) {
        ce ceVar = this.e;
        be beVar = ceVar.b;
        if (beVar.m != i) {
            ceVar.a.m = i;
            beVar.m = i;
            i();
        }
    }

    public void setNumber(int i) {
        int iMax = Math.max(0, i);
        ce ceVar = this.e;
        be beVar = ceVar.b;
        if (beVar.k != iMax) {
            ceVar.a.k = iMax;
            beVar.k = iMax;
            if (hasText()) {
                return;
            }
            d();
        }
    }

    public void setText(String str) {
        ce ceVar = this.e;
        if (TextUtils.equals(ceVar.b.j, str)) {
            return;
        }
        ceVar.a.j = str;
        ceVar.b.j = str;
        d();
    }

    public void setTextAppearance(int i) {
        ce ceVar = this.e;
        ceVar.a.d = Integer.valueOf(i);
        ceVar.b.d = Integer.valueOf(i);
        g();
    }

    public void setVerticalOffset(int i) {
        setVerticalOffsetWithoutText(i);
        setVerticalOffsetWithText(i);
    }

    public void setVerticalOffsetWithText(int i) {
        ce ceVar = this.e;
        ceVar.a.z = Integer.valueOf(i);
        ceVar.b.z = Integer.valueOf(i);
        k();
    }

    public void setVerticalOffsetWithoutText(int i) {
        ce ceVar = this.e;
        ceVar.a.x = Integer.valueOf(i);
        ceVar.b.x = Integer.valueOf(i);
        k();
    }

    public void setVerticalPadding(int i) {
        ce ceVar = this.e;
        if (i != ceVar.b.v.intValue()) {
            ceVar.a.v = Integer.valueOf(i);
            ceVar.b.v = Integer.valueOf(i);
            k();
        }
    }

    public void setVisible(boolean z) {
        ce ceVar = this.e;
        ceVar.a.t = Boolean.valueOf(z);
        ceVar.b.t = Boolean.valueOf(z);
        j();
    }

    public void updateBadgeCoordinates(View view, FrameLayout frameLayout) {
        WeakReference weakReference;
        this.l = new WeakReference(view);
        boolean z = de.USE_COMPAT_PARENT;
        byte b = 0;
        if (z && frameLayout == null) {
            ViewGroup viewGroup = (ViewGroup) view.getParent();
            if ((viewGroup == null || viewGroup.getId() != pg1.mtrl_anchor_parent) && ((weakReference = this.m) == null || weakReference.get() != viewGroup)) {
                ViewGroup viewGroup2 = (ViewGroup) view.getParent();
                viewGroup2.setClipChildren(false);
                viewGroup2.setClipToPadding(false);
                FrameLayout frameLayout2 = new FrameLayout(view.getContext());
                frameLayout2.setId(pg1.mtrl_anchor_parent);
                frameLayout2.setClipChildren(false);
                frameLayout2.setClipToPadding(false);
                frameLayout2.setLayoutParams(view.getLayoutParams());
                frameLayout2.setMinimumWidth(view.getWidth());
                frameLayout2.setMinimumHeight(view.getHeight());
                int iIndexOfChild = viewGroup.indexOfChild(view);
                viewGroup.removeViewAt(iIndexOfChild);
                view.setLayoutParams(new FrameLayout.LayoutParams(-1, -1));
                frameLayout2.addView(view);
                viewGroup.addView(frameLayout2, iIndexOfChild);
                this.m = new WeakReference(frameLayout2);
                frameLayout2.post(new ae(this, view, frameLayout2, b));
            }
        } else {
            this.m = new WeakReference(frameLayout);
        }
        if (!z) {
            ViewGroup viewGroup3 = (ViewGroup) view.getParent();
            viewGroup3.setClipChildren(false);
            viewGroup3.setClipToPadding(false);
        }
        k();
        invalidateSelf();
    }

    @Override // android.graphics.drawable.Drawable
    public void setColorFilter(ColorFilter colorFilter) {
    }

    public void updateBadgeCoordinates(View view) {
        updateBadgeCoordinates(view, (FrameLayout) null);
    }

    @Deprecated
    public void updateBadgeCoordinates(View view, ViewGroup viewGroup) {
        if (viewGroup instanceof FrameLayout) {
            updateBadgeCoordinates(view, (FrameLayout) viewGroup);
        } else {
            jj1.h("customBadgeParent must be a FrameLayout");
        }
    }
}
