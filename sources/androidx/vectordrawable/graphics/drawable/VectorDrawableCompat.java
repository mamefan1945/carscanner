package androidx.vectordrawable.graphics.drawable;

import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.ColorFilter;
import android.graphics.Matrix;
import android.graphics.Paint;
import android.graphics.PorterDuff;
import android.graphics.PorterDuffColorFilter;
import android.graphics.Rect;
import android.graphics.Region;
import android.graphics.drawable.Drawable;
import android.os.Build;
import android.util.AttributeSet;
import android.util.Log;
import android.util.TypedValue;
import android.util.Xml;
import androidx.constraintlayout.motion.widget.Key;
import androidx.core.graphics.drawable.DrawableCompat;
import defpackage.dp;
import defpackage.e72;
import defpackage.ha2;
import defpackage.ia2;
import defpackage.ib;
import defpackage.ja2;
import defpackage.la2;
import defpackage.nl1;
import defpackage.qf;
import defpackage.s6;
import defpackage.sa1;
import java.io.IOException;
import java.util.ArrayDeque;
import java.util.ArrayList;
import org.xmlpull.v1.XmlPullParser;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class VectorDrawableCompat extends VectorDrawableCommon {
    public static final PorterDuff.Mode j = PorterDuff.Mode.SRC_IN;
    public la2 b;
    public PorterDuffColorFilter c;
    public ColorFilter d;
    public boolean e;
    public boolean f;
    public final float[] g;
    public final Matrix h;
    public final Rect i;

    public VectorDrawableCompat() {
        this.f = true;
        this.g = new float[9];
        this.h = new Matrix();
        this.i = new Rect();
        la2 la2Var = new la2();
        la2Var.c = null;
        la2Var.d = j;
        la2Var.b = new e();
        this.b = la2Var;
    }

    public static VectorDrawableCompat create(Resources resources, int i, Resources.Theme theme) {
        int next;
        if (Build.VERSION.SDK_INT >= 24) {
            VectorDrawableCompat vectorDrawableCompat = new VectorDrawableCompat();
            ThreadLocal threadLocal = nl1.a;
            vectorDrawableCompat.a = resources.getDrawable(i, theme);
            return vectorDrawableCompat;
        }
        try {
            XmlResourceParser xml = resources.getXml(i);
            AttributeSet attributeSetAsAttributeSet = Xml.asAttributeSet(xml);
            do {
                next = xml.next();
                if (next == 2) {
                    break;
                }
            } while (next != 1);
            if (next == 2) {
                return createFromXmlInner(resources, (XmlPullParser) xml, attributeSetAsAttributeSet, theme);
            }
            throw new XmlPullParserException("No start tag found");
        } catch (IOException e) {
            Log.e("VectorDrawableCompat", "parser error", e);
            return null;
        } catch (XmlPullParserException e2) {
            Log.e("VectorDrawableCompat", "parser error", e2);
            return null;
        }
    }

    public static VectorDrawableCompat createFromXmlInner(Resources resources, XmlPullParser xmlPullParser, AttributeSet attributeSet, Resources.Theme theme) throws XmlPullParserException, IOException {
        VectorDrawableCompat vectorDrawableCompat = new VectorDrawableCompat();
        vectorDrawableCompat.inflate(resources, xmlPullParser, attributeSet, theme);
        return vectorDrawableCompat;
    }

    public final PorterDuffColorFilter a(ColorStateList colorStateList, PorterDuff.Mode mode) {
        if (colorStateList == null || mode == null) {
            return null;
        }
        return new PorterDuffColorFilter(colorStateList.getColorForState(getState(), 0), mode);
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ void applyTheme(Resources.Theme theme) {
        super.applyTheme(theme);
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean canApplyTheme() {
        Drawable drawable = this.a;
        if (drawable == null) {
            return false;
        }
        DrawableCompat.canApplyTheme(drawable);
        return false;
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ void clearColorFilter() {
        super.clearColorFilter();
    }

    @Override // android.graphics.drawable.Drawable
    public void draw(Canvas canvas) {
        Paint paint;
        Drawable drawable = this.a;
        if (drawable != null) {
            drawable.draw(canvas);
            return;
        }
        Rect rect = this.i;
        copyBounds(rect);
        if (rect.width() <= 0 || rect.height() <= 0) {
            return;
        }
        ColorFilter colorFilter = this.d;
        if (colorFilter == null) {
            colorFilter = this.c;
        }
        Matrix matrix = this.h;
        canvas.getMatrix(matrix);
        float[] fArr = this.g;
        matrix.getValues(fArr);
        float fAbs = Math.abs(fArr[0]);
        float fAbs2 = Math.abs(fArr[4]);
        float fAbs3 = Math.abs(fArr[1]);
        float fAbs4 = Math.abs(fArr[3]);
        if (fAbs3 != qf.HUE_RED || fAbs4 != qf.HUE_RED) {
            fAbs = 1.0f;
            fAbs2 = 1.0f;
        }
        int iWidth = (int) (rect.width() * fAbs);
        int iHeight = (int) (rect.height() * fAbs2);
        int iMin = Math.min(2048, iWidth);
        int iMin2 = Math.min(2048, iHeight);
        if (iMin <= 0 || iMin2 <= 0) {
            return;
        }
        int iSave = canvas.save();
        canvas.translate(rect.left, rect.top);
        if (isAutoMirrored() && DrawableCompat.getLayoutDirection(this) == 1) {
            canvas.translate(rect.width(), qf.HUE_RED);
            canvas.scale(-1.0f, 1.0f);
        }
        rect.offsetTo(0, 0);
        la2 la2Var = this.b;
        Bitmap bitmap = la2Var.f;
        if (bitmap == null || iMin != bitmap.getWidth() || iMin2 != la2Var.f.getHeight()) {
            la2Var.f = Bitmap.createBitmap(iMin, iMin2, Bitmap.Config.ARGB_8888);
            la2Var.k = true;
        }
        boolean z = this.f;
        la2 la2Var2 = this.b;
        if (!z) {
            la2Var2.f.eraseColor(0);
            Canvas canvas2 = new Canvas(la2Var2.f);
            e eVar = la2Var2.b;
            eVar.a(eVar.g, e.p, canvas2, iMin, iMin2);
        } else if (la2Var2.k || la2Var2.g != la2Var2.c || la2Var2.h != la2Var2.d || la2Var2.j != la2Var2.e || la2Var2.i != la2Var2.b.getRootAlpha()) {
            la2 la2Var3 = this.b;
            la2Var3.f.eraseColor(0);
            Canvas canvas3 = new Canvas(la2Var3.f);
            e eVar2 = la2Var3.b;
            eVar2.a(eVar2.g, e.p, canvas3, iMin, iMin2);
            la2 la2Var4 = this.b;
            la2Var4.g = la2Var4.c;
            la2Var4.h = la2Var4.d;
            la2Var4.i = la2Var4.b.getRootAlpha();
            la2Var4.j = la2Var4.e;
            la2Var4.k = false;
        }
        la2 la2Var5 = this.b;
        if (la2Var5.b.getRootAlpha() >= 255 && colorFilter == null) {
            paint = null;
        } else {
            if (la2Var5.l == null) {
                Paint paint2 = new Paint();
                la2Var5.l = paint2;
                paint2.setFilterBitmap(true);
            }
            la2Var5.l.setAlpha(la2Var5.b.getRootAlpha());
            la2Var5.l.setColorFilter(colorFilter);
            paint = la2Var5.l;
        }
        canvas.drawBitmap(la2Var5.f, (Rect) null, rect, paint);
        canvas.restoreToCount(iSave);
    }

    @Override // android.graphics.drawable.Drawable
    public final int getAlpha() {
        Drawable drawable = this.a;
        return drawable != null ? DrawableCompat.getAlpha(drawable) : this.b.b.getRootAlpha();
    }

    @Override // android.graphics.drawable.Drawable
    public final int getChangingConfigurations() {
        Drawable drawable = this.a;
        if (drawable != null) {
            return drawable.getChangingConfigurations();
        }
        return this.b.getChangingConfigurations() | super.getChangingConfigurations();
    }

    @Override // android.graphics.drawable.Drawable
    public final ColorFilter getColorFilter() {
        Drawable drawable = this.a;
        return drawable != null ? DrawableCompat.getColorFilter(drawable) : this.d;
    }

    @Override // android.graphics.drawable.Drawable
    public final Drawable.ConstantState getConstantState() {
        if (this.a != null && Build.VERSION.SDK_INT >= 24) {
            return new f(this.a.getConstantState());
        }
        this.b.a = getChangingConfigurations();
        return this.b;
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ Drawable getCurrent() {
        return super.getCurrent();
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicHeight() {
        Drawable drawable = this.a;
        return drawable != null ? drawable.getIntrinsicHeight() : (int) this.b.b.i;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicWidth() {
        Drawable drawable = this.a;
        return drawable != null ? drawable.getIntrinsicWidth() : (int) this.b.b.h;
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ int getMinimumHeight() {
        return super.getMinimumHeight();
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ int getMinimumWidth() {
        return super.getMinimumWidth();
    }

    @Override // android.graphics.drawable.Drawable
    public int getOpacity() {
        Drawable drawable = this.a;
        if (drawable != null) {
            return drawable.getOpacity();
        }
        return -3;
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ boolean getPadding(Rect rect) {
        return super.getPadding(rect);
    }

    public float getPixelSize() {
        e eVar;
        la2 la2Var = this.b;
        if (la2Var == null || (eVar = la2Var.b) == null) {
            return 1.0f;
        }
        float f = eVar.h;
        if (f == qf.HUE_RED) {
            return 1.0f;
        }
        float f2 = eVar.i;
        if (f2 == qf.HUE_RED) {
            return 1.0f;
        }
        float f3 = eVar.k;
        if (f3 == qf.HUE_RED) {
            return 1.0f;
        }
        float f4 = eVar.j;
        if (f4 == qf.HUE_RED) {
            return 1.0f;
        }
        return Math.min(f4 / f, f3 / f2);
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ int[] getState() {
        return super.getState();
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ Region getTransparentRegion() {
        return super.getTransparentRegion();
    }

    @Override // android.graphics.drawable.Drawable
    public final void inflate(Resources resources, XmlPullParser xmlPullParser, AttributeSet attributeSet, Resources.Theme theme) throws XmlPullParserException, IOException {
        int i;
        char c;
        int i2;
        Paint.Cap cap;
        Paint.Join join;
        Drawable drawable = this.a;
        if (drawable != null) {
            DrawableCompat.inflate(drawable, resources, xmlPullParser, attributeSet, theme);
            return;
        }
        la2 la2Var = this.b;
        la2Var.b = new e();
        TypedArray typedArrayE = e72.e(resources, theme, attributeSet, s6.a);
        la2 la2Var2 = this.b;
        e eVar = la2Var2.b;
        int iB = e72.b(typedArrayE, xmlPullParser, "tintMode", 6, -1);
        PorterDuff.Mode mode = PorterDuff.Mode.SRC_IN;
        if (iB == 3) {
            mode = PorterDuff.Mode.SRC_OVER;
        } else if (iB != 5) {
            if (iB != 9) {
                switch (iB) {
                    case 14:
                        mode = PorterDuff.Mode.MULTIPLY;
                        break;
                    case 15:
                        mode = PorterDuff.Mode.SCREEN;
                        break;
                    case 16:
                        mode = PorterDuff.Mode.ADD;
                        break;
                }
            } else {
                mode = PorterDuff.Mode.SRC_ATOP;
            }
        }
        la2Var2.d = mode;
        ColorStateList colorStateListA = null;
        int i3 = 1;
        if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "tint") != null) {
            TypedValue typedValue = new TypedValue();
            typedArrayE.getValue(1, typedValue);
            int i4 = typedValue.type;
            if (i4 == 2) {
                throw new UnsupportedOperationException("Failed to resolve attribute at index 1: " + typedValue);
            }
            if (i4 < 28 || i4 > 31) {
                Resources resources2 = typedArrayE.getResources();
                int resourceId = typedArrayE.getResourceId(1, 0);
                ThreadLocal threadLocal = dp.a;
                try {
                    colorStateListA = dp.a(resources2, resources2.getXml(resourceId), theme);
                } catch (Exception e) {
                    Log.e("CSLCompat", "Failed to inflate ColorStateList.", e);
                }
            } else {
                colorStateListA = ColorStateList.valueOf(typedValue.data);
            }
        }
        ColorStateList colorStateList = colorStateListA;
        if (colorStateList != null) {
            la2Var2.c = colorStateList;
        }
        boolean z = la2Var2.e;
        if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "autoMirrored") != null) {
            z = typedArrayE.getBoolean(5, z);
        }
        la2Var2.e = z;
        float f = eVar.j;
        if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "viewportWidth") != null) {
            f = typedArrayE.getFloat(7, f);
        }
        eVar.j = f;
        float f2 = eVar.k;
        if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "viewportHeight") != null) {
            f2 = typedArrayE.getFloat(8, f2);
        }
        eVar.k = f2;
        if (eVar.j <= qf.HUE_RED) {
            throw new XmlPullParserException(typedArrayE.getPositionDescription() + "<vector> tag requires viewportWidth > 0");
        }
        if (f2 <= qf.HUE_RED) {
            throw new XmlPullParserException(typedArrayE.getPositionDescription() + "<vector> tag requires viewportHeight > 0");
        }
        eVar.h = typedArrayE.getDimension(3, eVar.h);
        float dimension = typedArrayE.getDimension(2, eVar.i);
        eVar.i = dimension;
        if (eVar.h <= qf.HUE_RED) {
            throw new XmlPullParserException(typedArrayE.getPositionDescription() + "<vector> tag requires width > 0");
        }
        if (dimension <= qf.HUE_RED) {
            throw new XmlPullParserException(typedArrayE.getPositionDescription() + "<vector> tag requires height > 0");
        }
        float alpha = eVar.getAlpha();
        if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "alpha") != null) {
            alpha = typedArrayE.getFloat(4, alpha);
        }
        eVar.setAlpha(alpha);
        String string = typedArrayE.getString(0);
        if (string != null) {
            eVar.m = string;
            eVar.o.put(string, eVar);
        }
        typedArrayE.recycle();
        la2Var.a = getChangingConfigurations();
        la2Var.k = true;
        la2 la2Var3 = this.b;
        e eVar2 = la2Var3.b;
        ArrayDeque arrayDeque = new ArrayDeque();
        ja2 ja2Var = eVar2.g;
        ib ibVar = eVar2.o;
        arrayDeque.push(ja2Var);
        int eventType = xmlPullParser.getEventType();
        int depth = xmlPullParser.getDepth() + 1;
        boolean z2 = true;
        while (eventType != i3 && (xmlPullParser.getDepth() >= depth || eventType != 3)) {
            if (eventType == 2) {
                String name = xmlPullParser.getName();
                ja2 ja2Var2 = (ja2) arrayDeque.peek();
                if (ja2Var2 != null) {
                    ArrayList arrayList = ja2Var2.b;
                    i = depth;
                    if ("path".equals(name)) {
                        ia2 ia2Var = new ia2();
                        ia2Var.d = qf.HUE_RED;
                        ia2Var.f = 1.0f;
                        ia2Var.g = 1.0f;
                        ia2Var.h = qf.HUE_RED;
                        ia2Var.i = 1.0f;
                        ia2Var.j = qf.HUE_RED;
                        Paint.Cap cap2 = Paint.Cap.BUTT;
                        ia2Var.k = cap2;
                        Paint.Join join2 = Paint.Join.MITER;
                        ia2Var.l = join2;
                        ia2Var.m = 4.0f;
                        TypedArray typedArrayE2 = e72.e(resources, theme, attributeSet, s6.c);
                        if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "pathData") != null) {
                            String string2 = typedArrayE2.getString(0);
                            if (string2 != null) {
                                ia2Var.a = string2;
                            }
                            String string3 = typedArrayE2.getString(2);
                            if (string3 != null) {
                                ia2Var.mNodes = sa1.c(string3);
                            }
                            ia2Var.e = e72.a(typedArrayE2, xmlPullParser, theme, "fillColor", 1);
                            float f3 = ia2Var.g;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "fillAlpha") != null) {
                                f3 = typedArrayE2.getFloat(12, f3);
                            }
                            ia2Var.g = f3;
                            int i5 = xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "strokeLineCap") != null ? typedArrayE2.getInt(8, -1) : -1;
                            Paint.Cap cap3 = ia2Var.k;
                            if (i5 == 0) {
                                cap = cap2;
                            } else if (i5 != 1) {
                                cap = i5 != 2 ? cap3 : Paint.Cap.SQUARE;
                            } else {
                                cap = Paint.Cap.ROUND;
                            }
                            ia2Var.k = cap;
                            int i6 = xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "strokeLineJoin") != null ? typedArrayE2.getInt(9, -1) : -1;
                            Paint.Join join3 = ia2Var.l;
                            if (i6 == 0) {
                                join = join2;
                            } else if (i6 != 1) {
                                join = i6 != 2 ? join3 : Paint.Join.BEVEL;
                            } else {
                                join = Paint.Join.ROUND;
                            }
                            ia2Var.l = join;
                            float f4 = ia2Var.m;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "strokeMiterLimit") != null) {
                                f4 = typedArrayE2.getFloat(10, f4);
                            }
                            ia2Var.m = f4;
                            ia2Var.c = e72.a(typedArrayE2, xmlPullParser, theme, "strokeColor", 3);
                            float f5 = ia2Var.f;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "strokeAlpha") != null) {
                                f5 = typedArrayE2.getFloat(11, f5);
                            }
                            ia2Var.f = f5;
                            float f6 = ia2Var.d;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "strokeWidth") != null) {
                                f6 = typedArrayE2.getFloat(4, f6);
                            }
                            ia2Var.d = f6;
                            float f7 = ia2Var.i;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "trimPathEnd") != null) {
                                f7 = typedArrayE2.getFloat(6, f7);
                            }
                            ia2Var.i = f7;
                            float f8 = ia2Var.j;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "trimPathOffset") != null) {
                                f8 = typedArrayE2.getFloat(7, f8);
                            }
                            ia2Var.j = f8;
                            float f9 = ia2Var.h;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "trimPathStart") != null) {
                                f9 = typedArrayE2.getFloat(5, f9);
                            }
                            ia2Var.h = f9;
                            int i7 = ia2Var.b;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "fillType") != null) {
                                i7 = typedArrayE2.getInt(13, i7);
                            }
                            ia2Var.b = i7;
                        }
                        typedArrayE2.recycle();
                        arrayList.add(ia2Var);
                        if (ia2Var.getPathName() != null) {
                            ibVar.put(ia2Var.getPathName(), ia2Var);
                        }
                        la2Var3.a = la2Var3.a;
                        z2 = false;
                    } else {
                        c = '\b';
                        if ("clip-path".equals(name)) {
                            ha2 ha2Var = new ha2();
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "pathData") != null) {
                                TypedArray typedArrayE3 = e72.e(resources, theme, attributeSet, s6.d);
                                String string4 = typedArrayE3.getString(0);
                                if (string4 != null) {
                                    ha2Var.a = string4;
                                }
                                String string5 = typedArrayE3.getString(1);
                                if (string5 != null) {
                                    ha2Var.mNodes = sa1.c(string5);
                                }
                                ha2Var.b = !e72.d(xmlPullParser, "fillType") ? 0 : typedArrayE3.getInt(2, 0);
                                typedArrayE3.recycle();
                            }
                            arrayList.add(ha2Var);
                            if (ha2Var.getPathName() != null) {
                                ibVar.put(ha2Var.getPathName(), ha2Var);
                            }
                            la2Var3.a = la2Var3.a;
                        } else if ("group".equals(name)) {
                            ja2 ja2Var3 = new ja2();
                            TypedArray typedArrayE4 = e72.e(resources, theme, attributeSet, s6.b);
                            float f10 = ja2Var3.c;
                            if (e72.d(xmlPullParser, Key.ROTATION)) {
                                f10 = typedArrayE4.getFloat(5, f10);
                            }
                            ja2Var3.c = f10;
                            ja2Var3.d = typedArrayE4.getFloat(1, ja2Var3.d);
                            ja2Var3.e = typedArrayE4.getFloat(2, ja2Var3.e);
                            float f11 = ja2Var3.f;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "scaleX") != null) {
                                f11 = typedArrayE4.getFloat(3, f11);
                            }
                            ja2Var3.f = f11;
                            float f12 = ja2Var3.g;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "scaleY") != null) {
                                f12 = typedArrayE4.getFloat(4, f12);
                            }
                            ja2Var3.g = f12;
                            float f13 = ja2Var3.h;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "translateX") != null) {
                                f13 = typedArrayE4.getFloat(6, f13);
                            }
                            ja2Var3.h = f13;
                            float f14 = ja2Var3.i;
                            if (xmlPullParser.getAttributeValue("http://schemas.android.com/apk/res/android", "translateY") != null) {
                                f14 = typedArrayE4.getFloat(7, f14);
                            }
                            ja2Var3.i = f14;
                            String string6 = typedArrayE4.getString(0);
                            if (string6 != null) {
                                ja2Var3.k = string6;
                            }
                            ja2Var3.c();
                            typedArrayE4.recycle();
                            arrayList.add(ja2Var3);
                            arrayDeque.push(ja2Var3);
                            if (ja2Var3.getGroupName() != null) {
                                ibVar.put(ja2Var3.getGroupName(), ja2Var3);
                            }
                            la2Var3.a = la2Var3.a;
                        }
                    }
                    i2 = 1;
                } else {
                    i = depth;
                }
                c = '\b';
                i2 = 1;
            } else {
                i = depth;
                c = '\b';
                i2 = 1;
                if (eventType == 3 && "group".equals(xmlPullParser.getName())) {
                    arrayDeque.pop();
                }
            }
            eventType = xmlPullParser.next();
            i3 = i2;
            depth = i;
        }
        if (z2) {
            throw new XmlPullParserException("no path defined");
        }
        this.c = a(la2Var.c, la2Var.d);
    }

    @Override // android.graphics.drawable.Drawable
    public final void invalidateSelf() {
        Drawable drawable = this.a;
        if (drawable != null) {
            drawable.invalidateSelf();
        } else {
            super.invalidateSelf();
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean isAutoMirrored() {
        Drawable drawable = this.a;
        return drawable != null ? DrawableCompat.isAutoMirrored(drawable) : this.b.e;
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean isStateful() {
        Drawable drawable = this.a;
        if (drawable != null) {
            return drawable.isStateful();
        }
        if (super.isStateful()) {
            return true;
        }
        la2 la2Var = this.b;
        if (la2Var == null) {
            return false;
        }
        e eVar = la2Var.b;
        Boolean boolValueOf = eVar.n;
        if (boolValueOf == null) {
            boolValueOf = Boolean.valueOf(eVar.g.a());
            eVar.n = boolValueOf;
        }
        if (boolValueOf.booleanValue()) {
            return true;
        }
        ColorStateList colorStateList = this.b.c;
        return colorStateList != null && colorStateList.isStateful();
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ void jumpToCurrentState() {
        super.jumpToCurrentState();
    }

    @Override // android.graphics.drawable.Drawable
    public final Drawable mutate() {
        Drawable drawable = this.a;
        if (drawable != null) {
            drawable.mutate();
            return this;
        }
        if (!this.e && super.mutate() == this) {
            la2 la2Var = this.b;
            la2 la2Var2 = new la2();
            la2Var2.c = null;
            la2Var2.d = j;
            if (la2Var != null) {
                la2Var2.a = la2Var.a;
                e eVar = new e(la2Var.b);
                la2Var2.b = eVar;
                if (la2Var.b.e != null) {
                    eVar.e = new Paint(la2Var.b.e);
                }
                if (la2Var.b.d != null) {
                    la2Var2.b.d = new Paint(la2Var.b.d);
                }
                la2Var2.c = la2Var.c;
                la2Var2.d = la2Var.d;
                la2Var2.e = la2Var.e;
            }
            this.b = la2Var2;
            this.e = true;
        }
        return this;
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public void onBoundsChange(Rect rect) {
        Drawable drawable = this.a;
        if (drawable != null) {
            drawable.setBounds(rect);
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean onStateChange(int[] iArr) {
        boolean z;
        PorterDuff.Mode mode;
        Drawable drawable = this.a;
        if (drawable != null) {
            return drawable.setState(iArr);
        }
        la2 la2Var = this.b;
        ColorStateList colorStateList = la2Var.c;
        if (colorStateList == null || (mode = la2Var.d) == null) {
            z = false;
        } else {
            this.c = a(colorStateList, mode);
            invalidateSelf();
            z = true;
        }
        e eVar = la2Var.b;
        Boolean boolValueOf = eVar.n;
        if (boolValueOf == null) {
            boolValueOf = Boolean.valueOf(eVar.g.a());
            eVar.n = boolValueOf;
        }
        if (boolValueOf.booleanValue()) {
            boolean zB = la2Var.b.g.b(iArr);
            la2Var.k |= zB;
            if (zB) {
                invalidateSelf();
                return true;
            }
        }
        return z;
    }

    @Override // android.graphics.drawable.Drawable
    public final void scheduleSelf(Runnable runnable, long j2) {
        Drawable drawable = this.a;
        if (drawable != null) {
            drawable.scheduleSelf(runnable, j2);
        } else {
            super.scheduleSelf(runnable, j2);
        }
    }

    @Override // android.graphics.drawable.Drawable
    public void setAlpha(int i) {
        Drawable drawable = this.a;
        if (drawable != null) {
            drawable.setAlpha(i);
        } else if (this.b.b.getRootAlpha() != i) {
            this.b.b.setRootAlpha(i);
            invalidateSelf();
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void setAutoMirrored(boolean z) {
        Drawable drawable = this.a;
        if (drawable != null) {
            DrawableCompat.setAutoMirrored(drawable, z);
        } else {
            this.b.e = z;
        }
    }

    @Override // android.graphics.drawable.Drawable
    public void setColorFilter(ColorFilter colorFilter) {
        Drawable drawable = this.a;
        if (drawable != null) {
            drawable.setColorFilter(colorFilter);
        } else {
            this.d = colorFilter;
            invalidateSelf();
        }
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ void setFilterBitmap(boolean z) {
        super.setFilterBitmap(z);
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ void setHotspot(float f, float f2) {
        super.setHotspot(f, f2);
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ void setHotspotBounds(int i, int i2, int i3, int i4) {
        super.setHotspotBounds(i, i2, i3, i4);
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ boolean setState(int[] iArr) {
        return super.setState(iArr);
    }

    @Override // android.graphics.drawable.Drawable
    public final void setTint(int i) {
        Drawable drawable = this.a;
        if (drawable != null) {
            DrawableCompat.setTint(drawable, i);
        } else {
            setTintList(ColorStateList.valueOf(i));
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void setTintList(ColorStateList colorStateList) {
        Drawable drawable = this.a;
        if (drawable != null) {
            DrawableCompat.setTintList(drawable, colorStateList);
            return;
        }
        la2 la2Var = this.b;
        if (la2Var.c != colorStateList) {
            la2Var.c = colorStateList;
            this.c = a(colorStateList, la2Var.d);
            invalidateSelf();
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final void setTintMode(PorterDuff.Mode mode) {
        Drawable drawable = this.a;
        if (drawable != null) {
            DrawableCompat.setTintMode(drawable, mode);
            return;
        }
        la2 la2Var = this.b;
        if (la2Var.d != mode) {
            la2Var.d = mode;
            this.c = a(la2Var.c, mode);
            invalidateSelf();
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean setVisible(boolean z, boolean z2) {
        Drawable drawable = this.a;
        return drawable != null ? drawable.setVisible(z, z2) : super.setVisible(z, z2);
    }

    @Override // android.graphics.drawable.Drawable
    public final void unscheduleSelf(Runnable runnable) {
        Drawable drawable = this.a;
        if (drawable != null) {
            drawable.unscheduleSelf(runnable);
        } else {
            super.unscheduleSelf(runnable);
        }
    }

    @Override // androidx.vectordrawable.graphics.drawable.VectorDrawableCommon, android.graphics.drawable.Drawable
    public /* bridge */ /* synthetic */ void setColorFilter(int i, PorterDuff.Mode mode) {
        super.setColorFilter(i, mode);
    }

    public VectorDrawableCompat(la2 la2Var) {
        this.f = true;
        this.g = new float[9];
        this.h = new Matrix();
        this.i = new Rect();
        this.b = la2Var;
        this.c = a(la2Var.c, la2Var.d);
    }

    @Override // android.graphics.drawable.Drawable
    public final void inflate(Resources resources, XmlPullParser xmlPullParser, AttributeSet attributeSet) throws XmlPullParserException, IOException {
        Drawable drawable = this.a;
        if (drawable != null) {
            drawable.inflate(resources, xmlPullParser, attributeSet);
        } else {
            inflate(resources, xmlPullParser, attributeSet, null);
        }
    }
}
