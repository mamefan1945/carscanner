package defpackage;

import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.graphics.Canvas;
import android.graphics.ColorFilter;
import android.graphics.Outline;
import android.graphics.PorterDuff;
import android.graphics.Rect;
import android.graphics.drawable.Animatable;
import android.graphics.drawable.AnimationDrawable;
import android.graphics.drawable.Drawable;
import android.os.SystemClock;
import android.util.AttributeSet;
import android.util.StateSet;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.vectordrawable.graphics.drawable.AnimatedVectorDrawableCompat;
import androidx.vectordrawable.graphics.drawable.VectorDrawableCompat;
import java.io.IOException;
import org.xmlpull.v1.XmlPullParser;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c7 extends Drawable implements Drawable.Callback {
    public static final /* synthetic */ int t = 0;
    public z6 a;
    public Rect b;
    public Drawable c;
    public Drawable d;
    public boolean f;
    public boolean h;
    public h2 i;
    public long j;
    public long k;
    public d7 l;
    public z6 m;
    public boolean n;
    public z6 o;
    public b43 p;
    public boolean s;
    public int e = p11.ACTION_MASK;
    public int g = -1;
    public int q = -1;
    public int r = -1;

    public c7(z6 z6Var, Resources resources) {
        i(new z6(z6Var, this, resources));
        onStateChange(getState());
        jumpToCurrentState();
    }

    public static c7 c(Context context, Resources resources, XmlResourceParser xmlResourceParser, AttributeSet attributeSet, Resources.Theme theme) throws XmlPullParserException, IOException {
        int depth;
        int next;
        int next2;
        Context context2 = context;
        Resources resources2 = resources;
        String name = xmlResourceParser.getName();
        if (!name.equals("animated-selector")) {
            throw new XmlPullParserException(xmlResourceParser.getPositionDescription() + ": invalid animated-selector tag " + name);
        }
        Drawable drawable = null;
        c7 c7Var = new c7(null, null);
        TypedArray typedArrayE = e72.e(resources2, theme, attributeSet, ei1.AnimatedStateListDrawableCompat);
        int i = 1;
        c7Var.setVisible(typedArrayE.getBoolean(ei1.AnimatedStateListDrawableCompat_android_visible, true), true);
        z6 z6Var = c7Var.o;
        z6Var.d |= op.b(typedArrayE);
        z6Var.i = typedArrayE.getBoolean(ei1.AnimatedStateListDrawableCompat_android_variablePadding, z6Var.i);
        z6Var.l = typedArrayE.getBoolean(ei1.AnimatedStateListDrawableCompat_android_constantSize, z6Var.l);
        z6Var.y = typedArrayE.getInt(ei1.AnimatedStateListDrawableCompat_android_enterFadeDuration, z6Var.y);
        z6Var.z = typedArrayE.getInt(ei1.AnimatedStateListDrawableCompat_android_exitFadeDuration, z6Var.z);
        c7Var.setDither(typedArrayE.getBoolean(ei1.AnimatedStateListDrawableCompat_android_dither, z6Var.w));
        z6 z6Var2 = c7Var.a;
        boolean z = false;
        if (resources2 != null) {
            z6Var2.b = resources2;
            int i2 = resources2.getDisplayMetrics().densityDpi;
            if (i2 == 0) {
                i2 = 160;
            }
            int i3 = z6Var2.c;
            z6Var2.c = i2;
            if (i3 != i2) {
                z6Var2.m = false;
                z6Var2.j = false;
            }
        } else {
            z6Var2.getClass();
        }
        typedArrayE.recycle();
        int depth2 = xmlResourceParser.getDepth() + 1;
        while (true) {
            int next3 = xmlResourceParser.next();
            if (next3 == i || ((depth = xmlResourceParser.getDepth()) < depth2 && next3 == 3)) {
                break;
            }
            if (next3 == 2 && depth <= depth2) {
                if (xmlResourceParser.getName().equals("item")) {
                    TypedArray typedArrayE2 = e72.e(resources2, theme, attributeSet, ei1.AnimatedStateListDrawableItem);
                    int resourceId = typedArrayE2.getResourceId(ei1.AnimatedStateListDrawableItem_android_id, z ? 1 : 0);
                    int resourceId2 = typedArrayE2.getResourceId(ei1.AnimatedStateListDrawableItem_android_drawable, -1);
                    Drawable drawableF = resourceId2 > 0 ? hl1.d().f(context2, resourceId2) : drawable;
                    typedArrayE2.recycle();
                    int attributeCount = attributeSet.getAttributeCount();
                    int[] iArr = new int[attributeCount];
                    int i4 = z ? 1 : 0;
                    for (int i5 = i4 == true ? 1 : 0; i5 < attributeCount; i5++) {
                        int attributeNameResource = attributeSet.getAttributeNameResource(i5);
                        if (attributeNameResource != 0 && attributeNameResource != 16842960 && attributeNameResource != 16843161) {
                            int i6 = (i4 == true ? 1 : 0) + 1;
                            if (!attributeSet.getAttributeBooleanValue(i5, z)) {
                                attributeNameResource = -attributeNameResource;
                            }
                            iArr[i4 == true ? 1 : 0] = attributeNameResource;
                            i4 = i6;
                        }
                    }
                    int[] iArrTrimStateSet = StateSet.trimStateSet(iArr, i4 == true ? 1 : 0);
                    if (drawableF == null) {
                        do {
                            next = xmlResourceParser.next();
                        } while (next == 4);
                        if (next != 2) {
                            throw new XmlPullParserException(xmlResourceParser.getPositionDescription() + ": <item> tag requires a 'drawable' attribute or child tag defining a drawable");
                        }
                        drawableF = xmlResourceParser.getName().equals("vector") ? VectorDrawableCompat.createFromXmlInner(resources, (XmlPullParser) xmlResourceParser, attributeSet, theme) : op.a(resources, xmlResourceParser, attributeSet, theme);
                    }
                    if (drawableF == null) {
                        throw new XmlPullParserException(xmlResourceParser.getPositionDescription() + ": <item> tag requires a 'drawable' attribute or child tag defining a drawable");
                    }
                    z6 z6Var3 = c7Var.o;
                    int iA = z6Var3.a(drawableF);
                    z6Var3.H[iA] = iArrTrimStateSet;
                    z6Var3.J.put(iA, Integer.valueOf(resourceId));
                } else if (xmlResourceParser.getName().equals("transition")) {
                    TypedArray typedArrayE3 = e72.e(resources2, theme, attributeSet, ei1.AnimatedStateListDrawableTransition);
                    int resourceId3 = typedArrayE3.getResourceId(ei1.AnimatedStateListDrawableTransition_android_fromId, -1);
                    int resourceId4 = typedArrayE3.getResourceId(ei1.AnimatedStateListDrawableTransition_android_toId, -1);
                    int resourceId5 = typedArrayE3.getResourceId(ei1.AnimatedStateListDrawableTransition_android_drawable, -1);
                    Drawable drawableF2 = resourceId5 > 0 ? hl1.d().f(context2, resourceId5) : null;
                    boolean z2 = typedArrayE3.getBoolean(ei1.AnimatedStateListDrawableTransition_android_reversible, z);
                    typedArrayE3.recycle();
                    if (drawableF2 == null) {
                        do {
                            next2 = xmlResourceParser.next();
                        } while (next2 == 4);
                        if (next2 != 2) {
                            throw new XmlPullParserException(xmlResourceParser.getPositionDescription() + ": <transition> tag requires a 'drawable' attribute or child tag defining a drawable");
                        }
                        drawableF2 = xmlResourceParser.getName().equals("animated-vector") ? AnimatedVectorDrawableCompat.createFromXmlInner(context, resources, xmlResourceParser, attributeSet, theme) : op.a(resources, xmlResourceParser, attributeSet, theme);
                    }
                    if (drawableF2 == null) {
                        throw new XmlPullParserException(xmlResourceParser.getPositionDescription() + ": <transition> tag requires a 'drawable' attribute or child tag defining a drawable");
                    }
                    if (resourceId3 == -1 || resourceId4 == -1) {
                        throw new XmlPullParserException(xmlResourceParser.getPositionDescription() + ": <transition> tag requires 'fromId' & 'toId' attributes");
                    }
                    z6 z6Var4 = c7Var.o;
                    int iA2 = z6Var4.a(drawableF2);
                    long j = resourceId3;
                    long j2 = resourceId4;
                    long j3 = (j << 32) | j2;
                    long j4 = z2 ? 8589934592L : 0L;
                    long j5 = iA2;
                    z6Var4.I.a(j3, Long.valueOf(j5 | j4));
                    if (z2) {
                        z6Var4.I.a((j2 << 32) | j, Long.valueOf(j5 | 4294967296L | j4));
                    }
                    context2 = context;
                    resources2 = resources;
                    drawable = null;
                    i = 1;
                    z = false;
                } else {
                    context2 = context;
                    resources2 = resources;
                }
                drawable = null;
                i = 1;
            }
        }
        c7Var.onStateChange(c7Var.getState());
        return c7Var;
    }

    /* JADX WARN: Code duplicated, block: B:14:0x003d  */
    /* JADX WARN: Code duplicated, block: B:16:0x0043  */
    /* JADX WARN: Code duplicated, block: B:18:0x0047  */
    /* JADX WARN: Code duplicated, block: B:19:0x0050  */
    /* JADX WARN: Code duplicated, block: B:20:0x0061  */
    /* JADX WARN: Code duplicated, block: B:23:0x0066 A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:26:? A[ADDED_TO_REGION, RETURN, SYNTHETIC] */
    public final void a(boolean z) {
        boolean z2;
        Drawable drawable;
        long j;
        boolean z3 = true;
        this.f = true;
        long jUptimeMillis = SystemClock.uptimeMillis();
        Drawable drawable2 = this.c;
        if (drawable2 != null) {
            long j2 = this.j;
            if (j2 != 0) {
                if (j2 <= jUptimeMillis) {
                    drawable2.setAlpha(this.e);
                    this.j = 0L;
                } else {
                    drawable2.setAlpha(((255 - (((int) ((j2 - jUptimeMillis) * 255)) / this.a.y)) * this.e) / p11.ACTION_MASK);
                    z2 = true;
                }
            }
            drawable = this.d;
            if (drawable != null) {
                j = this.k;
                if (j == 0) {
                    if (j <= jUptimeMillis) {
                        drawable.setVisible(false, false);
                        this.d = null;
                        this.k = 0L;
                    } else {
                        drawable.setAlpha(((((int) ((j - jUptimeMillis) * 255)) / this.a.z) * this.e) / p11.ACTION_MASK);
                    }
                }
                if (z || !z3) {
                }
                scheduleSelf(this.i, jUptimeMillis + 16);
                return;
            }
            this.k = 0L;
            z3 = z2;
            if (z) {
            }
        }
        this.j = 0L;
        z2 = false;
        drawable = this.d;
        if (drawable != null) {
            j = this.k;
            if (j == 0) {
                if (j <= jUptimeMillis) {
                    drawable.setVisible(false, false);
                    this.d = null;
                    this.k = 0L;
                } else {
                    drawable.setAlpha(((((int) ((j - jUptimeMillis) * 255)) / this.a.z) * this.e) / p11.ACTION_MASK);
                }
            }
            if (z) {
            }
        }
        this.k = 0L;
        z3 = z2;
        if (z) {
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void applyTheme(Resources.Theme theme) {
        b(theme);
        onStateChange(getState());
    }

    public final void b(Resources.Theme theme) {
        z6 z6Var = this.a;
        if (theme == null) {
            z6Var.getClass();
            return;
        }
        z6Var.c();
        int i = z6Var.h;
        Drawable[] drawableArr = z6Var.g;
        for (int i2 = 0; i2 < i; i2++) {
            Drawable drawable = drawableArr[i2];
            if (drawable != null && DrawableCompat.canApplyTheme(drawable)) {
                DrawableCompat.applyTheme(drawableArr[i2], theme);
                z6Var.e |= drawableArr[i2].getChangingConfigurations();
            }
        }
        Resources resources = theme.getResources();
        if (resources != null) {
            z6Var.b = resources;
            int i3 = resources.getDisplayMetrics().densityDpi;
            if (i3 == 0) {
                i3 = 160;
            }
            int i4 = z6Var.c;
            z6Var.c = i3;
            if (i4 != i3) {
                z6Var.m = false;
                z6Var.j = false;
            }
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean canApplyTheme() {
        return this.a.canApplyTheme();
    }

    public final void d(Drawable drawable) {
        d7 d7Var = this.l;
        if (d7Var == null) {
            d7Var = new d7();
            this.l = d7Var;
        }
        d7Var.b = drawable.getCallback();
        drawable.setCallback(d7Var);
        try {
            if (this.a.y <= 0 && this.f) {
                drawable.setAlpha(this.e);
            }
            z6 z6Var = this.a;
            if (z6Var.C) {
                drawable.setColorFilter(z6Var.B);
            } else {
                if (z6Var.F) {
                    DrawableCompat.setTintList(drawable, z6Var.D);
                }
                z6 z6Var2 = this.a;
                if (z6Var2.G) {
                    DrawableCompat.setTintMode(drawable, z6Var2.E);
                }
            }
            drawable.setVisible(isVisible(), true);
            drawable.setDither(this.a.w);
            drawable.setState(getState());
            drawable.setLevel(getLevel());
            drawable.setBounds(getBounds());
            DrawableCompat.setLayoutDirection(drawable, DrawableCompat.getLayoutDirection(this));
            DrawableCompat.setAutoMirrored(drawable, this.a.A);
            Rect rect = this.b;
            if (rect != null) {
                DrawableCompat.setHotspotBounds(drawable, rect.left, rect.top, rect.right, rect.bottom);
            }
        } finally {
            d7 d7Var2 = this.l;
            Drawable.Callback callback = (Drawable.Callback) d7Var2.b;
            d7Var2.b = null;
            drawable.setCallback(callback);
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void draw(Canvas canvas) {
        Drawable drawable = this.c;
        if (drawable != null) {
            drawable.draw(canvas);
        }
        Drawable drawable2 = this.d;
        if (drawable2 != null) {
            drawable2.draw(canvas);
        }
    }

    public final void e() {
        boolean z;
        Drawable drawable = this.d;
        boolean z2 = true;
        if (drawable != null) {
            drawable.jumpToCurrentState();
            this.d = null;
            z = true;
        } else {
            z = false;
        }
        Drawable drawable2 = this.c;
        if (drawable2 != null) {
            drawable2.jumpToCurrentState();
            if (this.f) {
                this.c.setAlpha(this.e);
            }
        }
        if (this.k != 0) {
            this.k = 0L;
            z = true;
        }
        if (this.j != 0) {
            this.j = 0L;
        } else {
            z2 = z;
        }
        if (z2) {
            invalidateSelf();
        }
    }

    public final Drawable f() {
        if (!this.h && super.mutate() == this) {
            z6 z6Var = new z6(this.o, this, null);
            z6Var.I = z6Var.I.clone();
            z6Var.J = z6Var.J.m0clone();
            i(z6Var);
            this.h = true;
        }
        return this;
    }

    public final Drawable g() {
        if (!this.n) {
            f();
            z6 z6Var = this.m;
            z6Var.I = z6Var.I.clone();
            z6Var.J = z6Var.J.m0clone();
            this.n = true;
        }
        return this;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getAlpha() {
        return this.e;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getChangingConfigurations() {
        return this.a.getChangingConfigurations() | super.getChangingConfigurations();
    }

    @Override // android.graphics.drawable.Drawable
    public final Drawable.ConstantState getConstantState() {
        boolean z;
        z6 z6Var = this.a;
        if (!z6Var.u) {
            z6Var.c();
            z6Var.u = true;
            int i = z6Var.h;
            Drawable[] drawableArr = z6Var.g;
            int i2 = 0;
            while (true) {
                if (i2 >= i) {
                    z6Var.v = true;
                    z = true;
                    break;
                }
                if (drawableArr[i2].getConstantState() == null) {
                    z6Var.v = false;
                    z = false;
                    break;
                }
                i2++;
            }
        } else {
            z = z6Var.v;
        }
        if (!z) {
            return null;
        }
        this.a.d = getChangingConfigurations();
        return this.a;
    }

    @Override // android.graphics.drawable.Drawable
    public final Drawable getCurrent() {
        return this.c;
    }

    @Override // android.graphics.drawable.Drawable
    public final void getHotspotBounds(Rect rect) {
        Rect rect2 = this.b;
        if (rect2 != null) {
            rect.set(rect2);
        } else {
            super.getHotspotBounds(rect);
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicHeight() {
        z6 z6Var = this.a;
        if (z6Var.l) {
            if (!z6Var.m) {
                z6Var.b();
            }
            return z6Var.o;
        }
        Drawable drawable = this.c;
        if (drawable != null) {
            return drawable.getIntrinsicHeight();
        }
        return -1;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicWidth() {
        z6 z6Var = this.a;
        if (z6Var.l) {
            if (!z6Var.m) {
                z6Var.b();
            }
            return z6Var.n;
        }
        Drawable drawable = this.c;
        if (drawable != null) {
            return drawable.getIntrinsicWidth();
        }
        return -1;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getMinimumHeight() {
        z6 z6Var = this.a;
        if (z6Var.l) {
            if (!z6Var.m) {
                z6Var.b();
            }
            return z6Var.q;
        }
        Drawable drawable = this.c;
        if (drawable != null) {
            return drawable.getMinimumHeight();
        }
        return 0;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getMinimumWidth() {
        z6 z6Var = this.a;
        if (z6Var.l) {
            if (!z6Var.m) {
                z6Var.b();
            }
            return z6Var.p;
        }
        Drawable drawable = this.c;
        if (drawable != null) {
            return drawable.getMinimumWidth();
        }
        return 0;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getOpacity() {
        Drawable drawable = this.c;
        int opacity = -2;
        if (drawable != null && drawable.isVisible()) {
            z6 z6Var = this.a;
            if (z6Var.r) {
                return z6Var.s;
            }
            z6Var.c();
            int i = z6Var.h;
            Drawable[] drawableArr = z6Var.g;
            opacity = i > 0 ? drawableArr[0].getOpacity() : -2;
            for (int i2 = 1; i2 < i; i2++) {
                opacity = Drawable.resolveOpacity(opacity, drawableArr[i2].getOpacity());
            }
            z6Var.s = opacity;
            z6Var.r = true;
        }
        return opacity;
    }

    @Override // android.graphics.drawable.Drawable
    public final void getOutline(Outline outline) {
        Drawable drawable = this.c;
        if (drawable != null) {
            drawable.getOutline(outline);
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean getPadding(Rect rect) {
        z6 z6Var = this.a;
        Rect rect2 = null;
        boolean padding = false;
        if (!z6Var.i) {
            Rect rect3 = z6Var.k;
            if (rect3 != null || z6Var.j) {
                rect2 = rect3;
            } else {
                z6Var.c();
                Rect rect4 = new Rect();
                int i = z6Var.h;
                Drawable[] drawableArr = z6Var.g;
                for (int i2 = 0; i2 < i; i2++) {
                    if (drawableArr[i2].getPadding(rect4)) {
                        if (rect2 == null) {
                            rect2 = new Rect(0, 0, 0, 0);
                        }
                        int i3 = rect4.left;
                        if (i3 > rect2.left) {
                            rect2.left = i3;
                        }
                        int i4 = rect4.top;
                        if (i4 > rect2.top) {
                            rect2.top = i4;
                        }
                        int i5 = rect4.right;
                        if (i5 > rect2.right) {
                            rect2.right = i5;
                        }
                        int i6 = rect4.bottom;
                        if (i6 > rect2.bottom) {
                            rect2.bottom = i6;
                        }
                    }
                }
                z6Var.j = true;
                z6Var.k = rect2;
            }
        }
        if (rect2 != null) {
            rect.set(rect2);
            if ((rect2.left | rect2.top | rect2.bottom | rect2.right) != 0) {
                padding = true;
            }
        } else {
            Drawable drawable = this.c;
            padding = drawable != null ? drawable.getPadding(rect) : super.getPadding(rect);
        }
        if (this.a.A && DrawableCompat.getLayoutDirection(this) == 1) {
            int i7 = rect.left;
            rect.left = rect.right;
            rect.right = i7;
        }
        return padding;
    }

    /* JADX WARN: Code duplicated, block: B:26:0x0055  */
    public final boolean h(int i) {
        if (i == this.g) {
            return false;
        }
        long jUptimeMillis = SystemClock.uptimeMillis();
        if (this.a.z > 0) {
            Drawable drawable = this.d;
            if (drawable != null) {
                drawable.setVisible(false, false);
            }
            Drawable drawable2 = this.c;
            if (drawable2 != null) {
                this.d = drawable2;
                this.k = ((long) this.a.z) + jUptimeMillis;
            } else {
                this.d = null;
                this.k = 0L;
            }
        } else {
            Drawable drawable3 = this.c;
            if (drawable3 != null) {
                drawable3.setVisible(false, false);
            }
        }
        if (i >= 0) {
            z6 z6Var = this.a;
            if (i < z6Var.h) {
                Drawable drawableD = z6Var.d(i);
                this.c = drawableD;
                this.g = i;
                if (drawableD != null) {
                    int i2 = this.a.y;
                    if (i2 > 0) {
                        this.j = jUptimeMillis + ((long) i2);
                    }
                    d(drawableD);
                }
            } else {
                this.c = null;
                this.g = -1;
            }
        } else {
            this.c = null;
            this.g = -1;
        }
        if (this.j != 0 || this.k != 0) {
            h2 h2Var = this.i;
            if (h2Var == null) {
                this.i = new h2(this, (byte) 5);
            } else {
                unscheduleSelf(h2Var);
            }
            a(true);
        }
        invalidateSelf();
        return true;
    }

    public final void i(z6 z6Var) {
        this.a = z6Var;
        int i = this.g;
        if (i >= 0) {
            Drawable drawableD = z6Var.d(i);
            this.c = drawableD;
            if (drawableD != null) {
                d(drawableD);
            }
        }
        this.d = null;
        this.m = z6Var;
        this.o = z6Var;
    }

    @Override // android.graphics.drawable.Drawable.Callback
    public final void invalidateDrawable(Drawable drawable) {
        z6 z6Var = this.a;
        if (z6Var != null) {
            z6Var.r = false;
            z6Var.t = false;
        }
        if (drawable != this.c || getCallback() == null) {
            return;
        }
        getCallback().invalidateDrawable(this);
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean isAutoMirrored() {
        return this.a.A;
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean isStateful() {
        return true;
    }

    public final boolean j(boolean z, boolean z2) {
        boolean visible = super.setVisible(z, z2);
        Drawable drawable = this.d;
        if (drawable != null) {
            drawable.setVisible(z, z2);
        }
        Drawable drawable2 = this.c;
        if (drawable2 != null) {
            drawable2.setVisible(z, z2);
        }
        return visible;
    }

    @Override // android.graphics.drawable.Drawable
    public final void jumpToCurrentState() {
        e();
        b43 b43Var = this.p;
        if (b43Var != null) {
            b43Var.z();
            this.p = null;
            h(this.q);
            this.q = -1;
            this.r = -1;
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final Drawable mutate() {
        if (!this.s) {
            g();
            z6 z6Var = this.o;
            z6Var.I = z6Var.I.clone();
            z6Var.J = z6Var.J.m0clone();
            this.s = true;
        }
        return this;
    }

    @Override // android.graphics.drawable.Drawable
    public final void onBoundsChange(Rect rect) {
        Drawable drawable = this.d;
        if (drawable != null) {
            drawable.setBounds(rect);
        }
        Drawable drawable2 = this.c;
        if (drawable2 != null) {
            drawable2.setBounds(rect);
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean onLayoutDirectionChanged(int i) {
        z6 z6Var = this.a;
        int i2 = this.g;
        int i3 = z6Var.h;
        Drawable[] drawableArr = z6Var.g;
        boolean z = false;
        for (int i4 = 0; i4 < i3; i4++) {
            Drawable drawable = drawableArr[i4];
            if (drawable != null) {
                boolean layoutDirection = DrawableCompat.setLayoutDirection(drawable, i);
                if (i4 == i2) {
                    z = layoutDirection;
                }
            }
        }
        z6Var.x = i;
        return z;
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean onLevelChange(int i) {
        Drawable drawable = this.d;
        if (drawable != null) {
            return drawable.setLevel(i);
        }
        Drawable drawable2 = this.c;
        if (drawable2 != null) {
            return drawable2.setLevel(i);
        }
        return false;
    }

    /* JADX WARN: Code duplicated, block: B:50:0x00ed  */
    /* JADX WARN: Code duplicated, block: B:52:0x00f3  */
    /* JADX WARN: Multi-variable type inference failed */
    @Override // android.graphics.drawable.Drawable
    public final boolean onStateChange(int[] iArr) {
        int i;
        int iIntValue;
        b43 y6Var;
        boolean z = false;
        z = false;
        z6 z6Var = this.o;
        int iE = z6Var.e(iArr);
        if (iE < 0) {
            iE = z6Var.e(StateSet.WILD_CARD);
        }
        if (iE != this.g) {
            b43 b43Var = this.p;
            byte b = 1;
            if (b43Var != null) {
                if (iE != this.q) {
                    if (iE == this.r && b43Var.c()) {
                        b43Var.w();
                        this.q = this.r;
                        this.r = iE;
                    } else {
                        i = this.q;
                        b43Var.z();
                    }
                }
                z = true;
            } else {
                i = this.g;
            }
            this.p = null;
            this.r = -1;
            this.q = -1;
            z6 z6Var2 = this.o;
            if (i < 0) {
                z6Var2.getClass();
                iIntValue = 0;
            } else {
                iIntValue = ((Integer) z6Var2.J.get(i, 0)).intValue();
            }
            int iIntValue2 = iE < 0 ? 0 : ((Integer) z6Var2.J.get(iE, 0)).intValue();
            if (iIntValue2 != 0 && iIntValue != 0) {
                long j = (((long) iIntValue) << 32) | ((long) iIntValue2);
                int iLongValue = (int) ((Long) z6Var2.I.e(j)).longValue();
                if (iLongValue >= 0) {
                    boolean z2 = (((Long) z6Var2.I.e(j)).longValue() & 8589934592L) != 0;
                    h(iLongValue);
                    Drawable drawable = this.c;
                    if (drawable instanceof AnimationDrawable) {
                        y6Var = new a7((AnimationDrawable) drawable, (((Long) z6Var2.I.e(j)).longValue() & 4294967296L) != 0, z2);
                    } else if (drawable instanceof AnimatedVectorDrawableCompat) {
                        y6Var = new y6((AnimatedVectorDrawableCompat) drawable, b);
                    } else if (drawable instanceof Animatable) {
                        y6Var = new y6((Animatable) drawable, false ? (byte) 1 : (byte) 0);
                    } else if (h(iE)) {
                        z = true;
                    }
                    y6Var.x();
                    this.p = y6Var;
                    this.r = i;
                    this.q = iE;
                    z = true;
                } else if (h(iE)) {
                    z = true;
                }
            } else if (h(iE)) {
                z = true;
            }
        }
        Drawable drawable2 = this.c;
        return drawable2 != null ? (drawable2.setState(iArr) ? 1 : 0) | z : z;
    }

    @Override // android.graphics.drawable.Drawable.Callback
    public final void scheduleDrawable(Drawable drawable, Runnable runnable, long j) {
        if (drawable != this.c || getCallback() == null) {
            return;
        }
        getCallback().scheduleDrawable(this, runnable, j);
    }

    @Override // android.graphics.drawable.Drawable
    public final void setAlpha(int i) {
        if (this.f && this.e == i) {
            return;
        }
        this.f = true;
        this.e = i;
        Drawable drawable = this.c;
        if (drawable != null) {
            if (this.j == 0) {
                drawable.setAlpha(i);
            } else {
                a(false);
            }
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void setAutoMirrored(boolean z) {
        z6 z6Var = this.a;
        if (z6Var.A != z) {
            z6Var.A = z;
            Drawable drawable = this.c;
            if (drawable != null) {
                DrawableCompat.setAutoMirrored(drawable, z);
            }
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void setColorFilter(ColorFilter colorFilter) {
        z6 z6Var = this.a;
        z6Var.C = true;
        if (z6Var.B != colorFilter) {
            z6Var.B = colorFilter;
            Drawable drawable = this.c;
            if (drawable != null) {
                drawable.setColorFilter(colorFilter);
            }
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void setDither(boolean z) {
        z6 z6Var = this.a;
        if (z6Var.w != z) {
            z6Var.w = z;
            Drawable drawable = this.c;
            if (drawable != null) {
                drawable.setDither(z);
            }
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void setHotspot(float f, float f2) {
        Drawable drawable = this.c;
        if (drawable != null) {
            DrawableCompat.setHotspot(drawable, f, f2);
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void setHotspotBounds(int i, int i2, int i3, int i4) {
        Rect rect = this.b;
        if (rect == null) {
            this.b = new Rect(i, i2, i3, i4);
        } else {
            rect.set(i, i2, i3, i4);
        }
        Drawable drawable = this.c;
        if (drawable != null) {
            DrawableCompat.setHotspotBounds(drawable, i, i2, i3, i4);
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void setTint(int i) {
        setTintList(ColorStateList.valueOf(i));
    }

    @Override // android.graphics.drawable.Drawable
    public final void setTintList(ColorStateList colorStateList) {
        z6 z6Var = this.a;
        z6Var.F = true;
        if (z6Var.D != colorStateList) {
            z6Var.D = colorStateList;
            DrawableCompat.setTintList(this.c, colorStateList);
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void setTintMode(PorterDuff.Mode mode) {
        z6 z6Var = this.a;
        z6Var.G = true;
        if (z6Var.E != mode) {
            z6Var.E = mode;
            DrawableCompat.setTintMode(this.c, mode);
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean setVisible(boolean z, boolean z2) {
        boolean zJ = j(z, z2);
        b43 b43Var = this.p;
        if (b43Var != null && (zJ || z2)) {
            if (z) {
                b43Var.x();
                return zJ;
            }
            jumpToCurrentState();
        }
        return zJ;
    }

    @Override // android.graphics.drawable.Drawable.Callback
    public final void unscheduleDrawable(Drawable drawable, Runnable runnable) {
        if (drawable != this.c || getCallback() == null) {
            return;
        }
        getCallback().unscheduleDrawable(this, runnable);
    }
}
