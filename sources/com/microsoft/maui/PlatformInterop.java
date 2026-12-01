package com.microsoft.maui;

import android.R;
import android.app.Activity;
import android.content.Context;
import android.content.ContextWrapper;
import android.content.res.ColorStateList;
import android.graphics.BlendMode;
import android.graphics.Paint;
import android.graphics.PorterDuff;
import android.graphics.Rect;
import android.graphics.Typeface;
import android.graphics.drawable.Animatable;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import android.os.Build;
import android.text.Editable;
import android.text.InputFilter;
import android.util.DisplayMetrics;
import android.util.TypedValue;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewParent;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.widget.ImageView;
import android.widget.LinearLayout;
import androidx.appcompat.widget.SearchView;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.viewpager2.adapter.FragmentStateAdapter;
import androidx.viewpager2.widget.ViewPager2;
import androidx.window.layout.WindowMetricsCalculator;
import com.bumptech.glide.Glide;
import com.bumptech.glide.RequestBuilder;
import com.bumptech.glide.load.engine.DiskCacheStrategy;
import com.google.android.material.appbar.AppBarLayout;
import com.google.android.material.appbar.MaterialToolbar;
import com.google.android.material.bottomnavigation.BottomNavigationView;
import com.google.android.material.navigation.NavigationBarView;
import com.google.android.material.tabs.TabLayout;
import com.google.android.material.tabs.TabLayoutMediator;
import com.google.android.material.textfield.TextInputEditText;
import com.google.android.material.textfield.TextInputLayout;
import defpackage.a32;
import defpackage.eg;
import defpackage.fb0;
import defpackage.ib1;
import defpackage.jb1;
import defpackage.ni1;
import defpackage.pw2;
import defpackage.rg1;
import defpackage.t31;
import defpackage.xx0;
import defpackage.yx0;
import java.io.InputStream;
import java.util.ArrayList;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PlatformInterop {
    public static Activity a(Context context) {
        if (context == null) {
            return null;
        }
        if (context instanceof Activity) {
            return (Activity) context;
        }
        if (context instanceof ContextWrapper) {
            return a(((ContextWrapper) context).getBaseContext());
        }
        return null;
    }

    public static ColorStateList createEditTextColorStateList(ColorStateList colorStateList, int i) {
        if (colorStateList == null) {
            return getEditTextColorStateList(i, i);
        }
        int[][] iArr = pw2.c;
        if (iArr == null) {
            iArr = new int[][]{new int[]{R.attr.state_enabled}, new int[]{-16842910}};
            pw2.c = iArr;
        }
        for (int[] iArr2 : iArr) {
            if (colorStateList.getColorForState(iArr2, i) != i) {
                return getEditTextColorStateList(i, i);
            }
        }
        return null;
    }

    public static BottomNavigationView createNavigationBar(Context context, int i, LinearLayout linearLayout, NavigationBarView.OnItemSelectedListener onItemSelectedListener) {
        BottomNavigationView bottomNavigationView = new BottomNavigationView(context, null, i);
        bottomNavigationView.setLayoutParams(new LinearLayout.LayoutParams(-1, -2));
        bottomNavigationView.setOnItemSelectedListener(onItemSelectedListener);
        linearLayout.addView(bottomNavigationView);
        return bottomNavigationView;
    }

    public static FrameLayout createNavigationBarArea(Context context, LinearLayout linearLayout) {
        FrameLayout frameLayout = new FrameLayout(context);
        frameLayout.setId(View.generateViewId());
        LinearLayout.LayoutParams layoutParams = new LinearLayout.LayoutParams(-1, 0);
        layoutParams.gravity = 119;
        layoutParams.weight = 1.0f;
        frameLayout.setLayoutParams(layoutParams);
        linearLayout.addView(frameLayout);
        return frameLayout;
    }

    public static LinearLayout createNavigationBarOuterLayout(Context context) {
        LinearLayout linearLayout = new LinearLayout(context);
        linearLayout.setOrientation(1);
        linearLayout.setLayoutParams(new LinearLayout.LayoutParams(-1, -1));
        return linearLayout;
    }

    public static AppBarLayout createShellAppBar(Context context, int i, CoordinatorLayout coordinatorLayout) {
        AppBarLayout appBarLayout = new AppBarLayout(context, null, i);
        appBarLayout.setLayoutParams(new ViewGroup.LayoutParams(-1, -2));
        coordinatorLayout.addView(appBarLayout);
        return appBarLayout;
    }

    public static CoordinatorLayout createShellCoordinatorLayout(Context context) {
        CoordinatorLayout coordinatorLayout = new CoordinatorLayout(context);
        coordinatorLayout.setLayoutParams(new ViewGroup.LayoutParams(-1, -1));
        return coordinatorLayout;
    }

    public static TabLayout createShellTabLayout(Context context, AppBarLayout appBarLayout, int i) {
        TabLayout tabLayout = new TabLayout(context);
        AppBarLayout.LayoutParams layoutParams = new AppBarLayout.LayoutParams(-1, i);
        ((LinearLayout.LayoutParams) layoutParams).gravity = 80;
        tabLayout.setLayoutParams(layoutParams);
        tabLayout.setTabMode(0);
        appBarLayout.addView(tabLayout);
        return tabLayout;
    }

    public static ViewPager2 createShellViewPager(Context context, CoordinatorLayout coordinatorLayout, TabLayout tabLayout, TabLayoutMediator.TabConfigurationStrategy tabConfigurationStrategy, FragmentStateAdapter fragmentStateAdapter, ViewPager2.OnPageChangeCallback onPageChangeCallback) {
        ViewPager2 viewPager2 = new ViewPager2(context);
        CoordinatorLayout.LayoutParams layoutParams = new CoordinatorLayout.LayoutParams(-1, -1);
        layoutParams.setBehavior(new AppBarLayout.ScrollingViewBehavior());
        viewPager2.setOverScrollMode(2);
        viewPager2.setId(View.generateViewId());
        viewPager2.setLayoutParams(layoutParams);
        viewPager2.setAdapter(fragmentStateAdapter);
        viewPager2.registerOnPageChangeCallback(onPageChangeCallback);
        coordinatorLayout.addView(viewPager2);
        new TabLayoutMediator(tabLayout, viewPager2, tabConfigurationStrategy).attach();
        return viewPager2;
    }

    public static MaterialToolbar createToolbar(Context context, int i, int i2) {
        MaterialToolbar materialToolbar = new MaterialToolbar(context);
        AppBarLayout.LayoutParams layoutParams = new AppBarLayout.LayoutParams(-1, i);
        layoutParams.setScrollFlags(0);
        materialToolbar.setLayoutParams(layoutParams);
        if (i2 > 0) {
            materialToolbar.setPopupTheme(i2);
        }
        return materialToolbar;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static Animatable getAnimatable(Drawable drawable) {
        if (drawable instanceof Animatable) {
            return (Animatable) drawable;
        }
        return null;
    }

    public static ColorStateList getButtonColorStateList(int i, int i2, int i3, int i4) {
        int[][] iArr = pw2.f;
        if (iArr == null) {
            iArr = new int[][]{new int[]{R.attr.state_enabled}, new int[]{-16842910}, new int[]{-16842912}, new int[]{R.attr.state_pressed}};
            pw2.f = iArr;
        }
        return new ColorStateList(iArr, new int[]{i, i2, i3, i4});
    }

    public static ColorStateList getCheckBoxColorStateList(int i, int i2, int i3, int i4) {
        int[][] iArr = pw2.d;
        if (iArr == null) {
            iArr = new int[][]{new int[]{R.attr.state_enabled, R.attr.state_checked}, new int[]{R.attr.state_enabled, -16842912}, new int[]{-16842910, R.attr.state_checked}, new int[]{-16842910, -16842919}};
            pw2.d = iArr;
        }
        return new ColorStateList(iArr, new int[]{i, i2, i3, i4});
    }

    public static ColorStateList getColorStateListForToolbarStyleableAttribute(Context context, int i, int i2) {
        a32 a32VarF = a32.f(context, null, ni1.Toolbar, i);
        try {
            return a32VarF.a(i2);
        } finally {
            a32VarF.g();
        }
    }

    public static Rect getCurrentWindowMetrics(Activity activity) {
        return WindowMetricsCalculator.Companion.getOrCreate().a(activity).getBounds();
    }

    public static ColorStateList getDefaultColorStateList(int i) {
        return new ColorStateList(pw2.b, new int[]{i});
    }

    public static ColorStateList getEditTextColorStateList(int i, int i2) {
        int[][] iArr = pw2.c;
        if (iArr == null) {
            iArr = new int[][]{new int[]{R.attr.state_enabled}, new int[]{-16842910}};
            pw2.c = iArr;
        }
        return new ColorStateList(iArr, new int[]{i, i2});
    }

    public static Paint.FontMetrics getFontMetrics(Context context, float f) {
        DisplayMetrics displayMetrics;
        if (context == null || (displayMetrics = context.getResources().getDisplayMetrics()) == null) {
            return null;
        }
        ib1 ib1Var = new ib1();
        ib1Var.setTextSize(TypedValue.applyDimension(2, f, displayMetrics));
        return ib1Var.getFontMetrics();
    }

    public static String getGlyphHex(String str) {
        return fb0.a(str);
    }

    public static View getSemanticPlatformElement(View view) {
        if (view instanceof SearchView) {
            return view.findViewById(rg1.search_src_text);
        }
        if (view instanceof TextInputLayout) {
            EditText editText = ((TextInputLayout) view).getEditText();
            if (editText instanceof TextInputEditText) {
                return editText;
            }
        }
        return view;
    }

    public static ColorStateList getSwitchColorStateList(int i, int i2, int i3) {
        int[][] iArr = pw2.e;
        if (iArr == null) {
            iArr = new int[][]{new int[]{-16842910}, new int[]{R.attr.state_checked}, pw2.a};
            pw2.e = iArr;
        }
        return new ColorStateList(iArr, new int[]{i, i2, i3});
    }

    public static boolean isContextDestroyed(Context context) {
        Activity activityA = a(context);
        if (activityA != null) {
            return activityA.isFinishing() || activityA.isDestroyed();
        }
        return false;
    }

    public static boolean isImageViewCenterCrop(ImageView imageView) {
        return imageView.getScaleType() == ImageView.ScaleType.CENTER_CROP;
    }

    public static void loadImageFromFile(Context context, String str, ImageLoaderCallback imageLoaderCallback) {
        if (isContextDestroyed(context)) {
            imageLoaderCallback.onComplete(Boolean.FALSE, null, null);
        } else {
            new xx0(context, imageLoaderCallback, str).a(Glide.with(context).mo30load(str).error(imageLoaderCallback));
        }
    }

    public static void loadImageFromFont(Context context, int i, String str, Typeface typeface, float f, ImageLoaderCallback imageLoaderCallback) {
        if (isContextDestroyed(context)) {
            imageLoaderCallback.onComplete(Boolean.FALSE, null, null);
            return;
        }
        fb0 fb0Var = new fb0(i, str, f, typeface);
        new xx0(context, imageLoaderCallback, fb0Var).a(Glide.with(context).mo29load((Object) fb0Var).override(Integer.MIN_VALUE, Integer.MIN_VALUE).error(imageLoaderCallback));
    }

    public static void loadImageFromStream(Context context, InputStream inputStream, ImageLoaderCallback imageLoaderCallback) {
        if (isContextDestroyed(context)) {
            imageLoaderCallback.onComplete(Boolean.FALSE, null, null);
        } else {
            new xx0(context, imageLoaderCallback, inputStream).a((RequestBuilder) Glide.with(context).mo29load((Object) inputStream).override(Integer.MIN_VALUE, Integer.MIN_VALUE).error(imageLoaderCallback).diskCacheStrategy(DiskCacheStrategy.NONE).skipMemoryCache(true));
        }
    }

    public static void loadImageFromUri(Context context, String str, boolean z, ImageLoaderCallback imageLoaderCallback) {
        if (isContextDestroyed(context)) {
            imageLoaderCallback.onComplete(Boolean.FALSE, null, null);
            return;
        }
        Uri uri = Uri.parse(str);
        if (uri == null) {
            imageLoaderCallback.onComplete(Boolean.FALSE, null, null);
            return;
        }
        RequestBuilder<Drawable> requestBuilderMo26load = Glide.with(context).mo26load(uri);
        xx0 xx0Var = new xx0(context, imageLoaderCallback, uri);
        RequestBuilder<Drawable> requestBuilderError = requestBuilderMo26load.error(imageLoaderCallback);
        if (!z) {
            requestBuilderError = (RequestBuilder) requestBuilderError.diskCacheStrategy(DiskCacheStrategy.NONE).skipMemoryCache(true);
        }
        xx0Var.a(requestBuilderError);
    }

    public static long measureAndGetWidthAndHeight(View view, int i, int i2) {
        view.measure(i, i2);
        return (((long) view.getMeasuredWidth()) << 32) | (((long) view.getMeasuredHeight()) & 4294967295L);
    }

    public static void removeFromParent(View view) {
        ViewParent parent = view.getParent();
        if (parent == null) {
            return;
        }
        ((ViewGroup) parent).removeView(view);
    }

    public static void requestLayoutIfNeeded(View view) {
        if (view.isInLayout()) {
            view.post(new eg(view, (byte) 2));
        } else {
            view.requestLayout();
        }
    }

    public static void set(View view, int i, int i2, int i3, int i4, boolean z, float f, float f2, float f3, float f4, float f5, float f6, float f7, float f8, float f9, float f10) {
        requestLayoutIfNeeded(view);
        view.setVisibility(i);
        view.setLayoutDirection(i2);
        view.setMinimumHeight(i3);
        view.setMinimumWidth(i4);
        view.setEnabled(z);
        view.setAlpha(f);
        view.setTranslationX(f2);
        view.setTranslationY(f3);
        view.setScaleX(f4);
        view.setScaleY(f5);
        view.setRotation(f6);
        view.setRotationX(f7);
        view.setRotationY(f8);
        setPivotXIfNeeded(view, f9);
        setPivotYIfNeeded(view, f10);
    }

    public static void setClipBounds(View view, int i, int i2, int i3, int i4) {
        view.setClipBounds(new Rect(i, i2, i3, i4));
    }

    public static void setColorFilter(Drawable drawable, int i, int i2) {
        PorterDuff.Mode mode;
        BlendMode blendMode;
        if (Build.VERSION.SDK_INT < 29) {
            if (i2 == 0) {
                mode = PorterDuff.Mode.SRC_IN;
            } else if (i2 == 1) {
                mode = PorterDuff.Mode.MULTIPLY;
            } else {
                if (i2 != 2) {
                    t31.b("Invalid Mode");
                    return;
                }
                mode = PorterDuff.Mode.SRC_ATOP;
            }
            drawable.setColorFilter(i, mode);
            return;
        }
        jb1.i();
        if (i2 == 0) {
            blendMode = BlendMode.SRC_IN;
        } else if (i2 == 1) {
            blendMode = BlendMode.MULTIPLY;
        } else {
            if (i2 != 2) {
                t31.b("Invalid Mode");
                return;
            }
            blendMode = BlendMode.SRC_ATOP;
        }
        drawable.setColorFilter(jb1.d(i, blendMode));
    }

    public static void setContentDescriptionForAutomationId(View view, String str) {
        View semanticPlatformElement = getSemanticPlatformElement(view);
        int importantForAccessibility = semanticPlatformElement.getImportantForAccessibility();
        semanticPlatformElement.setContentDescription(str);
        if (importantForAccessibility == 0) {
            semanticPlatformElement.setImportantForAccessibility(0);
        }
    }

    public static void setLengthFilter(EditText editText, int i) {
        boolean z;
        if (i == -1) {
            i = Integer.MAX_VALUE;
        }
        ArrayList arrayList = new ArrayList(Arrays.asList(editText.getFilters()));
        boolean z2 = false;
        int i2 = 0;
        while (true) {
            z = true;
            if (i2 >= arrayList.size()) {
                break;
            }
            if (((InputFilter) arrayList.get(i2)) instanceof InputFilter.LengthFilter) {
                arrayList.remove(i2);
                z2 = true;
                break;
            }
            i2++;
        }
        if (i >= 0) {
            arrayList.add(new InputFilter.LengthFilter(i));
        } else {
            z = z2;
        }
        if (z) {
            editText.setFilters((InputFilter[]) arrayList.toArray(new InputFilter[arrayList.size()]));
        }
    }

    public static void setPivotXIfNeeded(View view, float f) {
        if (view.getPivotX() != f) {
            view.setPivotX(f);
        }
    }

    public static void setPivotYIfNeeded(View view, float f) {
        if (view.getPivotY() != f) {
            view.setPivotY(f);
        }
    }

    public static void updateMaxLength(EditText editText, int i) {
        setLengthFilter(editText, i);
        if (i < 0) {
            return;
        }
        Editable text = editText.getText();
        if (text.length() > i) {
            editText.setText(text.subSequence(0, i));
        }
    }

    public static void loadImageFromFile(ImageView imageView, String str, ImageLoaderCallback imageLoaderCallback) {
        new yx0(imageView, imageLoaderCallback, str).a(Glide.with(imageView).mo30load(str).error(imageLoaderCallback));
    }

    public static void loadImageFromFont(ImageView imageView, int i, String str, Typeface typeface, float f, ImageLoaderCallback imageLoaderCallback) {
        fb0 fb0Var = new fb0(i, str, f, typeface);
        new yx0(imageView, imageLoaderCallback, fb0Var).a(Glide.with(imageView).mo29load((Object) fb0Var).override(Integer.MIN_VALUE, Integer.MIN_VALUE).error(imageLoaderCallback));
    }

    public static void loadImageFromStream(ImageView imageView, InputStream inputStream, ImageLoaderCallback imageLoaderCallback) {
        new yx0(imageView, imageLoaderCallback, inputStream).a((RequestBuilder) Glide.with(imageView).mo29load((Object) inputStream).override(Integer.MIN_VALUE, Integer.MIN_VALUE).error(imageLoaderCallback).diskCacheStrategy(DiskCacheStrategy.NONE).skipMemoryCache(true));
    }

    public static void loadImageFromUri(ImageView imageView, String str, boolean z, ImageLoaderCallback imageLoaderCallback) {
        Uri uri = Uri.parse(str);
        if (uri == null) {
            imageLoaderCallback.onComplete(Boolean.FALSE, null, null);
            return;
        }
        RequestBuilder<Drawable> requestBuilderMo26load = Glide.with(imageView).mo26load(uri);
        yx0 yx0Var = new yx0(imageView, imageLoaderCallback, uri);
        RequestBuilder<Drawable> requestBuilderError = requestBuilderMo26load.error(imageLoaderCallback);
        if (!z) {
            requestBuilderError = (RequestBuilder) requestBuilderError.diskCacheStrategy(DiskCacheStrategy.NONE).skipMemoryCache(true);
        }
        yx0Var.a(requestBuilderError);
    }
}
