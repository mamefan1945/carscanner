package defpackage;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.XmlResourceParser;
import android.graphics.PorterDuff;
import android.graphics.PorterDuffColorFilter;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.LayerDrawable;
import android.os.Build;
import android.util.AttributeSet;
import android.util.Log;
import android.util.TypedValue;
import android.util.Xml;
import androidx.collection.SparseArrayCompat;
import androidx.core.content.ContextCompat;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.vectordrawable.graphics.drawable.VectorDrawableCompat;
import java.lang.ref.WeakReference;
import java.util.WeakHashMap;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hl1 {
    public static hl1 i;
    public WeakHashMap a;
    public qv1 b;
    public SparseArrayCompat c;
    public final WeakHashMap d = new WeakHashMap(0);
    public TypedValue e;
    public boolean f;
    public xq2 g;
    public static final PorterDuff.Mode h = PorterDuff.Mode.SRC_IN;
    public static final fl1 j = new fl1(6);

    public static synchronized hl1 d() {
        try {
            if (i == null) {
                hl1 hl1Var = new hl1();
                i = hl1Var;
                j(hl1Var);
            }
        } catch (Throwable th) {
            throw th;
        }
        return i;
    }

    public static synchronized PorterDuffColorFilter h(int i2, PorterDuff.Mode mode) {
        PorterDuffColorFilter porterDuffColorFilter;
        fl1 fl1Var = j;
        fl1Var.getClass();
        int i3 = (31 + i2) * 31;
        porterDuffColorFilter = (PorterDuffColorFilter) fl1Var.c(Integer.valueOf(mode.hashCode() + i3));
        if (porterDuffColorFilter == null) {
            porterDuffColorFilter = new PorterDuffColorFilter(i2, mode);
        }
        return porterDuffColorFilter;
    }

    public static void j(hl1 hl1Var) {
        if (Build.VERSION.SDK_INT < 24) {
            hl1Var.a("vector", new gl1((byte) 3));
            hl1Var.a("animated-vector", new gl1((byte) 2));
            hl1Var.a("animated-selector", new gl1((byte) 1));
            hl1Var.a("drawable", new gl1((byte) 0));
        }
    }

    public static void o(Drawable drawable, y22 y22Var, int[] iArr) {
        int[] state = drawable.getState();
        if (drawable.mutate() != drawable) {
            Log.d("ResourceManagerInternal", "Mutated drawable is not the same instance as the input.");
            return;
        }
        if ((drawable instanceof LayerDrawable) && drawable.isStateful()) {
            drawable.setState(new int[0]);
            drawable.setState(state);
        }
        boolean z = y22Var.mHasTintList;
        if (z || y22Var.mHasTintMode) {
            PorterDuffColorFilter porterDuffColorFilterH = null;
            ColorStateList colorStateList = z ? y22Var.mTintList : null;
            PorterDuff.Mode mode = y22Var.mHasTintMode ? y22Var.mTintMode : h;
            if (colorStateList != null && mode != null) {
                porterDuffColorFilterH = h(colorStateList.getColorForState(iArr, 0), mode);
            }
            drawable.setColorFilter(porterDuffColorFilterH);
        } else {
            drawable.clearColorFilter();
        }
        if (Build.VERSION.SDK_INT <= 23) {
            drawable.invalidateSelf();
        }
    }

    public final void a(String str, gl1 gl1Var) {
        qv1 qv1Var = this.b;
        if (qv1Var == null) {
            qv1Var = new qv1(0);
            this.b = qv1Var;
        }
        qv1Var.put(str, gl1Var);
    }

    public final synchronized void b(Context context, long j2, Drawable drawable) {
        try {
            Drawable.ConstantState constantState = drawable.getConstantState();
            if (constantState != null) {
                tu0 tu0Var = (tu0) this.d.get(context);
                if (tu0Var == null) {
                    tu0Var = new tu0();
                    this.d.put(context, tu0Var);
                }
                tu0Var.h(j2, new WeakReference(constantState));
            }
        } catch (Throwable th) {
            throw th;
        }
    }

    public final Drawable c(Context context, int i2) {
        TypedValue typedValue = this.e;
        if (typedValue == null) {
            typedValue = new TypedValue();
            this.e = typedValue;
        }
        context.getResources().getValue(i2, typedValue, true);
        long j2 = (((long) typedValue.assetCookie) << 32) | ((long) typedValue.data);
        Drawable drawableE = e(context, j2);
        if (drawableE != null) {
            return drawableE;
        }
        LayerDrawable layerDrawableC = null;
        if (this.g != null) {
            if (i2 == gg1.abc_cab_background_top_material) {
                layerDrawableC = new LayerDrawable(new Drawable[]{f(context, gg1.abc_cab_background_internal_bg), f(context, gg1.abc_cab_background_top_mtrl_alpha)});
            } else if (i2 == gg1.abc_ratingbar_material) {
                layerDrawableC = xq2.c(this, context, bg1.abc_star_big);
            } else if (i2 == gg1.abc_ratingbar_indicator_material) {
                layerDrawableC = xq2.c(this, context, bg1.abc_star_medium);
            } else if (i2 == gg1.abc_ratingbar_small_material) {
                layerDrawableC = xq2.c(this, context, bg1.abc_star_small);
            }
        }
        if (layerDrawableC != null) {
            layerDrawableC.setChangingConfigurations(typedValue.changingConfigurations);
            b(context, j2, layerDrawableC);
        }
        return layerDrawableC;
    }

    public final synchronized Drawable e(Context context, long j2) {
        tu0 tu0Var = (tu0) this.d.get(context);
        if (tu0Var == null) {
            return null;
        }
        WeakReference weakReference = (WeakReference) tu0Var.d(j2);
        if (weakReference != null) {
            Drawable.ConstantState constantState = (Drawable.ConstantState) weakReference.get();
            if (constantState != null) {
                return constantState.newDrawable(context.getResources());
            }
            tu0Var.i(j2);
        }
        return null;
    }

    public final synchronized Drawable f(Context context, int i2) {
        return g(context, i2, false);
    }

    public final synchronized Drawable g(Context context, int i2, boolean z) {
        Drawable drawableK;
        try {
            if (!this.f) {
                this.f = true;
                Drawable drawableF = f(context, cg1.abc_vector_test);
                if (drawableF == null || (!(drawableF instanceof VectorDrawableCompat) && !"android.graphics.drawable.VectorDrawable".equals(drawableF.getClass().getName()))) {
                    this.f = false;
                    throw new IllegalStateException("This app has been built with an incorrect configuration. Please configure your build for VectorDrawableCompat.");
                }
            }
            drawableK = k(context, i2);
            if (drawableK == null) {
                drawableK = c(context, i2);
            }
            if (drawableK == null) {
                drawableK = ContextCompat.getDrawable(context, i2);
            }
            if (drawableK != null) {
                drawableK = n(context, i2, z, drawableK);
            }
            if (drawableK != null) {
                v00.a(drawableK);
            }
        } catch (Throwable th) {
            throw th;
        }
        return drawableK;
    }

    public final synchronized ColorStateList i(Context context, int i2) {
        ColorStateList colorStateList;
        SparseArrayCompat sparseArrayCompat;
        WeakHashMap weakHashMap = this.a;
        ColorStateList colorStateListD = null;
        colorStateList = (weakHashMap == null || (sparseArrayCompat = (SparseArrayCompat) weakHashMap.get(context)) == null) ? null : (ColorStateList) sparseArrayCompat.get(i2);
        if (colorStateList == null) {
            xq2 xq2Var = this.g;
            if (xq2Var != null) {
                colorStateListD = xq2Var.d(context, i2);
            }
            if (colorStateListD != null) {
                WeakHashMap weakHashMap2 = this.a;
                if (weakHashMap2 == null) {
                    weakHashMap2 = new WeakHashMap();
                    this.a = weakHashMap2;
                }
                SparseArrayCompat sparseArrayCompat2 = (SparseArrayCompat) weakHashMap2.get(context);
                if (sparseArrayCompat2 == null) {
                    sparseArrayCompat2 = new SparseArrayCompat();
                    this.a.put(context, sparseArrayCompat2);
                }
                sparseArrayCompat2.append(i2, colorStateListD);
            }
            colorStateList = colorStateListD;
        }
        return colorStateList;
    }

    public final Drawable k(Context context, int i2) {
        int next;
        qv1 qv1Var = this.b;
        if (qv1Var == null || qv1Var.isEmpty()) {
            return null;
        }
        SparseArrayCompat sparseArrayCompat = this.c;
        if (sparseArrayCompat != null) {
            String str = (String) sparseArrayCompat.get(i2);
            if ("appcompat_skip_skip".equals(str)) {
                return null;
            }
            if (str != null && this.b.get(str) == null) {
                return null;
            }
        } else {
            this.c = new SparseArrayCompat();
        }
        TypedValue typedValue = this.e;
        if (typedValue == null) {
            typedValue = new TypedValue();
            this.e = typedValue;
        }
        Resources resources = context.getResources();
        resources.getValue(i2, typedValue, true);
        long j2 = (((long) typedValue.assetCookie) << 32) | ((long) typedValue.data);
        Drawable drawableE = e(context, j2);
        if (drawableE != null) {
            return drawableE;
        }
        CharSequence charSequence = typedValue.string;
        if (charSequence != null && charSequence.toString().endsWith(".xml")) {
            try {
                XmlResourceParser xml = resources.getXml(i2);
                AttributeSet attributeSetAsAttributeSet = Xml.asAttributeSet(xml);
                do {
                    next = xml.next();
                    if (next == 2) {
                        break;
                    }
                } while (next != 1);
                if (next != 2) {
                    throw new XmlPullParserException("No start tag found");
                }
                String name = xml.getName();
                this.c.append(i2, name);
                gl1 gl1Var = (gl1) this.b.get(name);
                if (gl1Var != null) {
                    drawableE = gl1Var.a(context, xml, attributeSetAsAttributeSet, context.getTheme());
                }
                if (drawableE != null) {
                    drawableE.setChangingConfigurations(typedValue.changingConfigurations);
                    b(context, j2, drawableE);
                }
            } catch (Exception e) {
                Log.e("ResourceManagerInternal", "Exception while inflating drawable", e);
            }
        }
        if (drawableE == null) {
            this.c.append(i2, "appcompat_skip_skip");
        }
        return drawableE;
    }

    public final synchronized void l(Context context) {
        tu0 tu0Var = (tu0) this.d.get(context);
        if (tu0Var != null) {
            tu0Var.b();
        }
    }

    public final synchronized void m(xq2 xq2Var) {
        this.g = xq2Var;
    }

    /* JADX WARN: Code duplicated, block: B:49:0x00e8  */
    /* JADX WARN: Code duplicated, block: B:51:0x00f9  */
    public final Drawable n(Context context, int i2, boolean z, Drawable drawable) {
        int i3;
        boolean z2;
        int iRound;
        Drawable drawableMutate;
        ColorStateList colorStateListI = i(context, i2);
        PorterDuff.Mode mode = null;
        if (colorStateListI != null) {
            Drawable drawableWrap = DrawableCompat.wrap(drawable.mutate());
            DrawableCompat.setTintList(drawableWrap, colorStateListI);
            if (this.g != null && i2 == gg1.abc_switch_thumb_material) {
                mode = PorterDuff.Mode.MULTIPLY;
            }
            if (mode != null) {
                DrawableCompat.setTintMode(drawableWrap, mode);
            }
            return drawableWrap;
        }
        if (this.g != null) {
            if (i2 == gg1.abc_seekbar_track_material) {
                LayerDrawable layerDrawable = (LayerDrawable) drawable;
                Drawable drawableFindDrawableByLayerId = layerDrawable.findDrawableByLayerId(R.id.background);
                int i4 = of1.colorControlNormal;
                int iC = z12.c(context, i4);
                PorterDuff.Mode mode2 = z8.b;
                xq2.e(drawableFindDrawableByLayerId, iC, mode2);
                xq2.e(layerDrawable.findDrawableByLayerId(R.id.secondaryProgress), z12.c(context, i4), mode2);
                xq2.e(layerDrawable.findDrawableByLayerId(R.id.progress), z12.c(context, of1.colorControlActivated), mode2);
                return drawable;
            }
            if (i2 == gg1.abc_ratingbar_material || i2 == gg1.abc_ratingbar_indicator_material || i2 == gg1.abc_ratingbar_small_material) {
                LayerDrawable layerDrawable2 = (LayerDrawable) drawable;
                Drawable drawableFindDrawableByLayerId2 = layerDrawable2.findDrawableByLayerId(R.id.background);
                int iB = z12.b(context, of1.colorControlNormal);
                PorterDuff.Mode mode3 = z8.b;
                xq2.e(drawableFindDrawableByLayerId2, iB, mode3);
                Drawable drawableFindDrawableByLayerId3 = layerDrawable2.findDrawableByLayerId(R.id.secondaryProgress);
                int i5 = of1.colorControlActivated;
                xq2.e(drawableFindDrawableByLayerId3, z12.c(context, i5), mode3);
                xq2.e(layerDrawable2.findDrawableByLayerId(R.id.progress), z12.c(context, i5), mode3);
                return drawable;
            }
        }
        xq2 xq2Var = this.g;
        boolean z3 = false;
        if (xq2Var != null) {
            PorterDuff.Mode mode4 = z8.b;
            if (xq2.a((int[]) xq2Var.a, i2)) {
                i3 = of1.colorControlNormal;
            } else if (xq2.a((int[]) xq2Var.c, i2)) {
                i3 = of1.colorControlActivated;
            } else {
                if (xq2.a((int[]) xq2Var.d, i2)) {
                    mode4 = PorterDuff.Mode.MULTIPLY;
                } else {
                    if (i2 == gg1.abc_list_divider_mtrl_alpha) {
                        iRound = Math.round(40.8f);
                        i3 = 16842800;
                        z2 = true;
                    } else {
                        if (i2 != gg1.abc_dialog_material_background) {
                            i3 = 0;
                            z2 = false;
                        }
                        iRound = -1;
                    }
                    if (z2) {
                        drawableMutate = drawable.mutate();
                        drawableMutate.setColorFilter(z8.c(z12.c(context, i3), mode4));
                        if (iRound != -1) {
                            drawableMutate.setAlpha(iRound);
                        }
                        z3 = true;
                    }
                }
                i3 = 16842801;
            }
            z2 = true;
            iRound = -1;
            if (z2) {
                drawableMutate = drawable.mutate();
                drawableMutate.setColorFilter(z8.c(z12.c(context, i3), mode4));
                if (iRound != -1) {
                    drawableMutate.setAlpha(iRound);
                }
                z3 = true;
            }
        }
        if (z3 || !z) {
            return drawable;
        }
        return null;
    }
}
