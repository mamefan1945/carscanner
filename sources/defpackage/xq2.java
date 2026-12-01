package defpackage;

import android.R;
import android.app.Application;
import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.PorterDuff;
import android.graphics.Shader;
import android.graphics.drawable.BitmapDrawable;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.LayerDrawable;
import android.os.Bundle;
import android.os.Handler;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.core.graphics.ColorUtils;
import java.util.Collections;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xq2 implements yl3 {
    public final Object a;
    public final Object b;
    public final Object c;
    public final Object d;
    public final Object e;
    public Object f;

    public xq2() {
        this.a = new int[]{gg1.abc_textfield_search_default_mtrl_alpha, gg1.abc_textfield_default_mtrl_alpha, gg1.abc_ab_share_pack_mtrl_alpha};
        this.b = new int[]{gg1.abc_ic_commit_search_api_mtrl_alpha, gg1.abc_seekbar_tick_mark_material, gg1.abc_ic_menu_share_mtrl_alpha, gg1.abc_ic_menu_copy_mtrl_am_alpha, gg1.abc_ic_menu_cut_mtrl_alpha, gg1.abc_ic_menu_selectall_mtrl_alpha, gg1.abc_ic_menu_paste_mtrl_am_alpha};
        this.c = new int[]{gg1.abc_textfield_activated_mtrl_alpha, gg1.abc_textfield_search_activated_mtrl_alpha, gg1.abc_cab_background_top_mtrl_alpha, gg1.abc_text_cursor_material, gg1.abc_text_select_handle_left_mtrl, gg1.abc_text_select_handle_middle_mtrl, gg1.abc_text_select_handle_right_mtrl};
        this.d = new int[]{gg1.abc_popup_background_mtrl_mult, gg1.abc_cab_background_internal_bg, gg1.abc_menu_hardkey_panel_mtrl_mult};
        this.e = new int[]{gg1.abc_tab_indicator_material, gg1.abc_textfield_search_material};
        this.f = new int[]{gg1.abc_btn_check_material, gg1.abc_btn_radio_material, gg1.abc_btn_check_material_anim, gg1.abc_btn_radio_material_anim};
    }

    public static boolean a(int[] iArr, int i) {
        for (int i2 : iArr) {
            if (i2 == i) {
                return true;
            }
        }
        return false;
    }

    public static ColorStateList b(Context context, int i) {
        int iC = z12.c(context, of1.colorControlHighlight);
        return new ColorStateList(new int[][]{z12.b, z12.d, z12.c, z12.f}, new int[]{z12.b(context, of1.colorButtonNormal), ColorUtils.compositeColors(iC, i), ColorUtils.compositeColors(iC, i), i});
    }

    public static LayerDrawable c(hl1 hl1Var, Context context, int i) {
        BitmapDrawable bitmapDrawable;
        BitmapDrawable bitmapDrawable2;
        BitmapDrawable bitmapDrawable3;
        int dimensionPixelSize = context.getResources().getDimensionPixelSize(i);
        Drawable drawableF = hl1Var.f(context, gg1.abc_star_black_48dp);
        Drawable drawableF2 = hl1Var.f(context, gg1.abc_star_half_black_48dp);
        if ((drawableF instanceof BitmapDrawable) && drawableF.getIntrinsicWidth() == dimensionPixelSize && drawableF.getIntrinsicHeight() == dimensionPixelSize) {
            bitmapDrawable = (BitmapDrawable) drawableF;
            bitmapDrawable2 = new BitmapDrawable(bitmapDrawable.getBitmap());
        } else {
            Bitmap bitmapCreateBitmap = Bitmap.createBitmap(dimensionPixelSize, dimensionPixelSize, Bitmap.Config.ARGB_8888);
            Canvas canvas = new Canvas(bitmapCreateBitmap);
            drawableF.setBounds(0, 0, dimensionPixelSize, dimensionPixelSize);
            drawableF.draw(canvas);
            bitmapDrawable = new BitmapDrawable(bitmapCreateBitmap);
            bitmapDrawable2 = new BitmapDrawable(bitmapCreateBitmap);
        }
        bitmapDrawable2.setTileModeX(Shader.TileMode.REPEAT);
        if ((drawableF2 instanceof BitmapDrawable) && drawableF2.getIntrinsicWidth() == dimensionPixelSize && drawableF2.getIntrinsicHeight() == dimensionPixelSize) {
            bitmapDrawable3 = (BitmapDrawable) drawableF2;
        } else {
            Bitmap bitmapCreateBitmap2 = Bitmap.createBitmap(dimensionPixelSize, dimensionPixelSize, Bitmap.Config.ARGB_8888);
            Canvas canvas2 = new Canvas(bitmapCreateBitmap2);
            drawableF2.setBounds(0, 0, dimensionPixelSize, dimensionPixelSize);
            drawableF2.draw(canvas2);
            bitmapDrawable3 = new BitmapDrawable(bitmapCreateBitmap2);
        }
        LayerDrawable layerDrawable = new LayerDrawable(new Drawable[]{bitmapDrawable, bitmapDrawable3, bitmapDrawable2});
        layerDrawable.setId(0, R.id.background);
        layerDrawable.setId(1, R.id.secondaryProgress);
        layerDrawable.setId(2, R.id.progress);
        return layerDrawable;
    }

    public static void e(Drawable drawable, int i, PorterDuff.Mode mode) {
        Drawable drawableMutate = drawable.mutate();
        if (mode == null) {
            mode = z8.b;
        }
        drawableMutate.setColorFilter(z8.c(i, mode));
    }

    public static void g(Context context, String str) {
        Bundle bundle = new Bundle();
        bundle.putString("action", "no_ads_fallback");
        bundle.putString("flow", str);
        is2 is2Var = is2.e;
        ea3 ea3Var = is2Var.a;
        String str2 = is2Var.c.afmaVersion;
        ea3Var.getClass();
        ea3.k(context, str2, bundle);
    }

    public ColorStateList d(Context context, int i) {
        if (i == gg1.abc_edit_text_material) {
            return AppCompatResources.getColorStateList(context, vf1.abc_tint_edittext);
        }
        if (i == gg1.abc_switch_track_mtrl_alpha) {
            return AppCompatResources.getColorStateList(context, vf1.abc_tint_switch_track);
        }
        if (i != gg1.abc_switch_thumb_material) {
            if (i == gg1.abc_btn_default_mtrl_shape) {
                return b(context, z12.c(context, of1.colorButtonNormal));
            }
            if (i == gg1.abc_btn_borderless_material) {
                return b(context, 0);
            }
            if (i == gg1.abc_btn_colored_material) {
                return b(context, z12.c(context, of1.colorAccent));
            }
            if (i == gg1.abc_spinner_mtrl_am_alpha || i == gg1.abc_spinner_textfield_background_material) {
                return AppCompatResources.getColorStateList(context, vf1.abc_tint_spinner);
            }
            if (a((int[]) this.b, i)) {
                return z12.d(context, of1.colorControlNormal);
            }
            if (a((int[]) this.e, i)) {
                return AppCompatResources.getColorStateList(context, vf1.abc_tint_default);
            }
            if (a((int[]) this.f, i)) {
                return AppCompatResources.getColorStateList(context, vf1.abc_tint_btn_checkable);
            }
            if (i == gg1.abc_seekbar_thumb_material) {
                return AppCompatResources.getColorStateList(context, vf1.abc_tint_seek_thumb);
            }
            return null;
        }
        int[][] iArr = new int[3][];
        int[] iArr2 = new int[3];
        int i2 = of1.colorSwitchThumbNormal;
        ColorStateList colorStateListD = z12.d(context, i2);
        if (colorStateListD == null || !colorStateListD.isStateful()) {
            iArr[0] = z12.b;
            iArr2[0] = z12.b(context, i2);
            iArr[1] = z12.e;
            iArr2[1] = z12.c(context, of1.colorControlActivated);
            iArr[2] = z12.f;
            iArr2[2] = z12.c(context, i2);
        } else {
            int[] iArr3 = z12.b;
            iArr[0] = iArr3;
            iArr2[0] = colorStateListD.getColorForState(iArr3, 0);
            iArr[1] = z12.e;
            iArr2[1] = z12.c(context, of1.colorControlActivated);
            iArr[2] = z12.f;
            iArr2[2] = colorStateListD.getDefaultColor();
        }
        return new ColorStateList(iArr, iArr2);
    }

    @Override // defpackage.yl3
    /* JADX INFO: renamed from: f, reason: merged with bridge method [inline-methods] */
    public j03 zzb() {
        Application application = (Application) ((yl3) this.a).zzb();
        mz2 mz2Var = (mz2) ((xl3) this.b).zzb();
        Handler handler = w33.zza;
        gw.v(handler);
        Executor executor = w33.zzb;
        gw.v(executor);
        return new j03(application, mz2Var, handler, executor, (l73) ((yl3) this.c).zzb(), ((dp2) ((yl3) this.d)).zzb(), (ct2) ((qw2) this.e).zzb(), (hp2) ((yl3) this.f).zzb());
    }

    public xq2(Set set, String str, String str2, kv1 kv1Var) {
        Set setUnmodifiableSet = set == null ? Collections.EMPTY_SET : Collections.unmodifiableSet(set);
        this.a = setUnmodifiableSet;
        Map map = Collections.EMPTY_MAP;
        this.c = str;
        this.d = str2;
        this.e = kv1Var == null ? kv1.zaa : kv1Var;
        HashSet hashSet = new HashSet(setUnmodifiableSet);
        Iterator it = map.values().iterator();
        if (!it.hasNext()) {
            this.b = Collections.unmodifiableSet(hashSet);
        } else {
            it.next().getClass();
            ui2.a();
            throw null;
        }
    }

    public /* synthetic */ xq2(Object obj, Object obj2, Object obj3, Object obj4, Object obj5, Object obj6) {
        this.a = obj;
        this.b = obj2;
        this.c = obj3;
        this.d = obj4;
        this.e = obj5;
        this.f = obj6;
    }
}
