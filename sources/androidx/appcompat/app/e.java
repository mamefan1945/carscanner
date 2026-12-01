package androidx.appcompat.app;

import android.R;
import android.app.Activity;
import android.app.Dialog;
import android.app.UiModeManager;
import android.content.ComponentName;
import android.content.Context;
import android.content.ContextWrapper;
import android.content.pm.ActivityInfo;
import android.content.pm.PackageManager;
import android.content.res.Configuration;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.location.LocationManager;
import android.media.AudioManager;
import android.os.Build;
import android.os.Bundle;
import android.text.TextUtils;
import android.util.AndroidRuntimeException;
import android.util.AttributeSet;
import android.util.Log;
import android.util.TypedValue;
import android.view.ContextThemeWrapper;
import android.view.KeyCharacterMap;
import android.view.KeyEvent;
import android.view.LayoutInflater;
import android.view.MenuInflater;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewConfiguration;
import android.view.ViewGroup;
import android.view.Window;
import android.view.WindowManager;
import android.widget.FrameLayout;
import android.widget.PopupWindow;
import android.widget.TextView;
import android.window.OnBackInvokedCallback;
import android.window.OnBackInvokedDispatcher;
import androidx.appcompat.view.ActionMode;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.widget.ActionBarContextView;
import androidx.appcompat.widget.ActionBarOverlayLayout;
import androidx.appcompat.widget.AppCompatEditText;
import androidx.appcompat.widget.AppCompatImageButton;
import androidx.appcompat.widget.AppCompatImageView;
import androidx.appcompat.widget.ContentFrameLayout;
import androidx.appcompat.widget.Toolbar;
import androidx.appcompat.widget.ViewStubCompat;
import androidx.core.app.ActivityCompat;
import androidx.core.os.LocaleListCompat;
import androidx.core.view.ViewCompat;
import androidx.core.view.ViewPropertyAnimatorCompat;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import defpackage.a32;
import defpackage.ao;
import defpackage.b8;
import defpackage.e9;
import defpackage.gv0;
import defpackage.h2;
import defpackage.h8;
import defpackage.h9;
import defpackage.ih1;
import defpackage.im0;
import defpackage.j8;
import defpackage.j9;
import defpackage.jj1;
import defpackage.k8;
import defpackage.l8;
import defpackage.m41;
import defpackage.m8;
import defpackage.ma2;
import defpackage.my1;
import defpackage.n8;
import defpackage.na;
import defpackage.ni1;
import defpackage.o8;
import defpackage.oa;
import defpackage.of1;
import defpackage.pa;
import defpackage.pw;
import defpackage.q8;
import defpackage.qf;
import defpackage.qv1;
import defpackage.r8;
import defpackage.rg1;
import defpackage.rs;
import defpackage.rz1;
import defpackage.s8;
import defpackage.u8;
import defpackage.ua;
import defpackage.v8;
import defpackage.v9;
import defpackage.vd2;
import defpackage.vh1;
import defpackage.w8;
import defpackage.wd2;
import defpackage.wp0;
import defpackage.x8;
import defpackage.y23;
import defpackage.y7;
import defpackage.z8;
import java.lang.ref.WeakReference;
import java.lang.reflect.Field;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.util.LinkedHashSet;
import java.util.Locale;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e extends AppCompatDelegate implements MenuBuilder.Callback, LayoutInflater.Factory2 {
    public static final qv1 i0 = new qv1(0);
    public static final int[] j0 = {R.attr.windowBackground};
    public static final boolean k0 = !"robolectric".equals(Build.FINGERPRINT);
    public boolean A;
    public ViewGroup B;
    public TextView C;
    public View D;
    public boolean E;
    public boolean F;
    public boolean G;
    public boolean H;
    public boolean I;
    public boolean J;
    public boolean K;
    public boolean L;
    public w8[] M;
    public w8 N;
    public boolean O;
    public boolean P;
    public boolean Q;
    public boolean R;
    public Configuration S;
    public int T;
    public int U;
    public int V;
    public boolean W;
    public s8 X;
    public s8 Y;
    public boolean Z;
    public int a0;
    public boolean c0;
    public Rect d0;
    public Rect e0;
    public pa f0;
    public OnBackInvokedDispatcher g0;
    public OnBackInvokedCallback h0;
    public final Object j;
    public final Context k;
    public Window l;
    public r8 m;
    public final AppCompatCallback n;
    public ActionBar o;
    public rz1 p;
    public CharSequence q;
    public pw r;
    public l8 s;
    public x8 t;
    public ActionMode u;
    public ActionBarContextView v;
    public PopupWindow w;
    public j8 x;
    public ViewPropertyAnimatorCompat y = null;
    public boolean z = true;
    public final h2 b0 = new h2(this, 1);

    public e(Context context, Window window, AppCompatCallback appCompatCallback, Object obj) {
        AppCompatActivity appCompatActivity = null;
        this.T = -100;
        this.k = context;
        this.n = appCompatCallback;
        this.j = obj;
        if (obj instanceof Dialog) {
            while (context != null) {
                if (!(context instanceof AppCompatActivity)) {
                    if (!(context instanceof ContextWrapper)) {
                        break;
                    } else {
                        context = ((ContextWrapper) context).getBaseContext();
                    }
                } else {
                    appCompatActivity = (AppCompatActivity) context;
                    break;
                }
            }
            if (appCompatActivity != null) {
                this.T = appCompatActivity.getDelegate().getLocalNightMode();
            }
        }
        if (this.T == -100) {
            String name = this.j.getClass().getName();
            qv1 qv1Var = i0;
            Integer num = (Integer) qv1Var.get(name);
            if (num != null) {
                this.T = num.intValue();
                qv1Var.remove(this.j.getClass().getName());
            }
        }
        if (window != null) {
            g(window);
        }
        z8.d();
    }

    public static LocaleListCompat h(Context context) {
        LocaleListCompat localeListCompat;
        LocaleListCompat emptyLocaleList;
        int i = Build.VERSION.SDK_INT;
        if (i >= 33 || (localeListCompat = AppCompatDelegate.c) == null) {
            return null;
        }
        LocaleListCompat localeListCompatS = s(context.getApplicationContext().getResources().getConfiguration());
        int i2 = 0;
        if (i < 24) {
            emptyLocaleList = localeListCompat.isEmpty() ? LocaleListCompat.getEmptyLocaleList() : LocaleListCompat.forLanguageTags(n8.b(localeListCompat.get(0)));
        } else if (localeListCompat.isEmpty()) {
            emptyLocaleList = LocaleListCompat.getEmptyLocaleList();
        } else {
            LinkedHashSet linkedHashSet = new LinkedHashSet();
            while (i2 < localeListCompatS.size() + localeListCompat.size()) {
                Locale locale = i2 < localeListCompat.size() ? localeListCompat.get(i2) : localeListCompatS.get(i2 - localeListCompat.size());
                if (locale != null) {
                    linkedHashSet.add(locale);
                }
                i2++;
            }
            emptyLocaleList = LocaleListCompat.create((Locale[]) linkedHashSet.toArray(new Locale[linkedHashSet.size()]));
        }
        return emptyLocaleList.isEmpty() ? localeListCompatS : emptyLocaleList;
    }

    public static Configuration l(Context context, int i, LocaleListCompat localeListCompat, Configuration configuration, boolean z) {
        int i2;
        if (i == 1) {
            i2 = 16;
        } else if (i != 2) {
            i2 = z ? 0 : context.getApplicationContext().getResources().getConfiguration().uiMode & 48;
        } else {
            i2 = 32;
        }
        Configuration configuration2 = new Configuration();
        configuration2.fontScale = qf.HUE_RED;
        if (configuration != null) {
            configuration2.setTo(configuration);
        }
        configuration2.uiMode = i2 | (configuration2.uiMode & (-49));
        if (localeListCompat != null) {
            if (Build.VERSION.SDK_INT >= 24) {
                o8.d(configuration2, localeListCompat);
                return configuration2;
            }
            configuration2.setLocale(localeListCompat.get(0));
            configuration2.setLayoutDirection(localeListCompat.get(0));
        }
        return configuration2;
    }

    public static LocaleListCompat s(Configuration configuration) {
        return Build.VERSION.SDK_INT >= 24 ? o8.b(configuration) : LocaleListCompat.forLanguageTags(n8.b(configuration.locale));
    }

    public final void A() {
        if (this.A) {
            throw new AndroidRuntimeException("Window feature must be requested before adding content");
        }
    }

    public final void B() {
        OnBackInvokedCallback onBackInvokedCallback;
        if (Build.VERSION.SDK_INT >= 33) {
            boolean z = false;
            if (this.g0 != null && (t(0).m || this.u != null)) {
                z = true;
            }
            if (z && this.h0 == null) {
                this.h0 = q8.b(this.g0, this);
            } else {
                if (z || (onBackInvokedCallback = this.h0) == null) {
                    return;
                }
                q8.c(this.g0, onBackInvokedCallback);
                this.h0 = null;
            }
        }
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void a() throws IllegalAccessException {
        LocaleListCompat localeListCompat;
        Context context = this.k;
        byte b = 1;
        if (AppCompatDelegate.c(context) && (localeListCompat = AppCompatDelegate.c) != null && !localeListCompat.equals(AppCompatDelegate.d)) {
            AppCompatDelegate.a.execute(new b8(context, b));
        }
        f(true, true);
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void addContentView(View view, ViewGroup.LayoutParams layoutParams) {
        o();
        ((ViewGroup) this.B.findViewById(R.id.content)).addView(view, layoutParams);
        this.m.a(this.l.getCallback());
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final boolean applyDayNight() {
        return f(true, true);
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final Context attachBaseContext2(Context context) {
        Configuration configuration;
        this.P = true;
        int defaultNightMode = this.T;
        if (defaultNightMode == -100) {
            defaultNightMode = AppCompatDelegate.getDefaultNightMode();
        }
        int iV = v(context, defaultNightMode);
        if (AppCompatDelegate.c(context)) {
            AppCompatDelegate.e(context);
        }
        LocaleListCompat localeListCompatH = h(context);
        if (context instanceof ContextThemeWrapper) {
            try {
                ((ContextThemeWrapper) context).applyOverrideConfiguration(l(context, iV, localeListCompatH, null, false));
                return context;
            } catch (IllegalStateException unused) {
            }
        }
        if (context instanceof rs) {
            try {
                ((rs) context).a(l(context, iV, localeListCompatH, null, false));
                return context;
            } catch (IllegalStateException unused2) {
            }
        }
        if (!k0) {
            return super.attachBaseContext2(context);
        }
        Configuration configuration2 = new Configuration();
        configuration2.uiMode = -1;
        configuration2.fontScale = qf.HUE_RED;
        Configuration configuration3 = context.createConfigurationContext(configuration2).getResources().getConfiguration();
        Configuration configuration4 = context.getResources().getConfiguration();
        configuration3.uiMode = configuration4.uiMode;
        if (configuration3.equals(configuration4)) {
            configuration = null;
        } else {
            configuration = new Configuration();
            configuration.fontScale = qf.HUE_RED;
            if (configuration3.diff(configuration4) != 0) {
                float f = configuration3.fontScale;
                float f2 = configuration4.fontScale;
                if (f != f2) {
                    configuration.fontScale = f2;
                }
                int i = configuration3.mcc;
                int i2 = configuration4.mcc;
                if (i != i2) {
                    configuration.mcc = i2;
                }
                int i3 = configuration3.mnc;
                int i4 = configuration4.mnc;
                if (i3 != i4) {
                    configuration.mnc = i4;
                }
                int i5 = Build.VERSION.SDK_INT;
                if (i5 >= 24) {
                    o8.a(configuration3, configuration4, configuration);
                } else if (!Objects.equals(configuration3.locale, configuration4.locale)) {
                    configuration.locale = configuration4.locale;
                }
                int i6 = configuration3.touchscreen;
                int i7 = configuration4.touchscreen;
                if (i6 != i7) {
                    configuration.touchscreen = i7;
                }
                int i8 = configuration3.keyboard;
                int i9 = configuration4.keyboard;
                if (i8 != i9) {
                    configuration.keyboard = i9;
                }
                int i10 = configuration3.keyboardHidden;
                int i11 = configuration4.keyboardHidden;
                if (i10 != i11) {
                    configuration.keyboardHidden = i11;
                }
                int i12 = configuration3.navigation;
                int i13 = configuration4.navigation;
                if (i12 != i13) {
                    configuration.navigation = i13;
                }
                int i14 = configuration3.navigationHidden;
                int i15 = configuration4.navigationHidden;
                if (i14 != i15) {
                    configuration.navigationHidden = i15;
                }
                int i16 = configuration3.orientation;
                int i17 = configuration4.orientation;
                if (i16 != i17) {
                    configuration.orientation = i17;
                }
                int i18 = configuration3.screenLayout & 15;
                int i19 = configuration4.screenLayout & 15;
                if (i18 != i19) {
                    configuration.screenLayout |= i19;
                }
                int i20 = configuration3.screenLayout & 192;
                int i21 = configuration4.screenLayout & 192;
                if (i20 != i21) {
                    configuration.screenLayout |= i21;
                }
                int i22 = configuration3.screenLayout & 48;
                int i23 = configuration4.screenLayout & 48;
                if (i22 != i23) {
                    configuration.screenLayout |= i23;
                }
                int i24 = configuration3.screenLayout & vd2.EDGE_TO_EDGE_FLAGS;
                int i25 = configuration4.screenLayout & vd2.EDGE_TO_EDGE_FLAGS;
                if (i24 != i25) {
                    configuration.screenLayout |= i25;
                }
                if (i5 >= 26) {
                    if ((configuration3.colorMode & 3) != (configuration4.colorMode & 3)) {
                        configuration.colorMode |= configuration4.colorMode & 3;
                    }
                    if ((configuration3.colorMode & 12) != (configuration4.colorMode & 12)) {
                        configuration.colorMode |= configuration4.colorMode & 12;
                    }
                }
                int i26 = configuration3.uiMode & 15;
                int i27 = configuration4.uiMode & 15;
                if (i26 != i27) {
                    configuration.uiMode |= i27;
                }
                int i28 = configuration3.uiMode & 48;
                int i29 = configuration4.uiMode & 48;
                if (i28 != i29) {
                    configuration.uiMode |= i29;
                }
                int i30 = configuration3.screenWidthDp;
                int i31 = configuration4.screenWidthDp;
                if (i30 != i31) {
                    configuration.screenWidthDp = i31;
                }
                int i32 = configuration3.screenHeightDp;
                int i33 = configuration4.screenHeightDp;
                if (i32 != i33) {
                    configuration.screenHeightDp = i33;
                }
                int i34 = configuration3.smallestScreenWidthDp;
                int i35 = configuration4.smallestScreenWidthDp;
                if (i34 != i35) {
                    configuration.smallestScreenWidthDp = i35;
                }
                int i36 = configuration3.densityDpi;
                int i37 = configuration4.densityDpi;
                if (i36 != i37) {
                    configuration.densityDpi = i37;
                }
            }
        }
        Configuration configurationL = l(context, iV, localeListCompatH, configuration, true);
        rs rsVar = new rs(context, vh1.Theme_AppCompat_Empty);
        rsVar.a(configurationL);
        try {
            if (context.getTheme() != null) {
                Resources.Theme theme = rsVar.getTheme();
                if (Build.VERSION.SDK_INT >= 29) {
                    ua.w(theme);
                } else {
                    synchronized (y23.b) {
                        if (!y23.d) {
                            try {
                                Method declaredMethod = Resources.Theme.class.getDeclaredMethod("rebase", null);
                                y23.c = declaredMethod;
                                declaredMethod.setAccessible(true);
                            } catch (NoSuchMethodException e) {
                                Log.i("ResourcesCompat", "Failed to retrieve rebase() method", e);
                            }
                            y23.d = true;
                        }
                        Method method = y23.c;
                        if (method != null) {
                            try {
                                method.invoke(theme, null);
                            } catch (IllegalAccessException | InvocationTargetException e2) {
                                Log.i("ResourcesCompat", "Failed to invoke rebase() method via reflection", e2);
                                y23.c = null;
                            }
                        }
                    }
                }
            }
        } catch (NullPointerException unused3) {
        }
        return super.attachBaseContext2(rsVar);
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final View createView(View view, String str, Context context, AttributeSet attributeSet) {
        View h9Var;
        pa paVar = this.f0;
        View view2 = null;
        if (paVar == null) {
            int[] iArr = ni1.AppCompatTheme;
            Context context2 = this.k;
            TypedArray typedArrayObtainStyledAttributes = context2.obtainStyledAttributes(iArr);
            String string = typedArrayObtainStyledAttributes.getString(ni1.AppCompatTheme_viewInflaterClass);
            typedArrayObtainStyledAttributes.recycle();
            if (string == null) {
                paVar = new pa();
                this.f0 = paVar;
            } else {
                try {
                    paVar = (pa) context2.getClassLoader().loadClass(string).getDeclaredConstructor(null).newInstance(null);
                    this.f0 = paVar;
                } catch (Throwable th) {
                    Log.i("AppCompatDelegate", "Failed to instantiate custom view inflater " + string + ". Falling back to default.", th);
                    paVar = new pa();
                    this.f0 = paVar;
                }
            }
        }
        boolean z = ma2.a;
        paVar.getClass();
        TypedArray typedArrayObtainStyledAttributes2 = context.obtainStyledAttributes(attributeSet, ni1.View, 0, 0);
        int resourceId = typedArrayObtainStyledAttributes2.getResourceId(ni1.View_theme, 0);
        if (resourceId != 0) {
            Log.i("AppCompatViewInflater", "app:theme is now deprecated. Please move to using android:theme instead.");
        }
        typedArrayObtainStyledAttributes2.recycle();
        Context rsVar = (resourceId == 0 || ((context instanceof rs) && ((rs) context).a == resourceId)) ? context : new rs(context, resourceId);
        str.getClass();
        switch (str) {
            case "RatingBar":
                h9Var = new h9(rsVar, attributeSet);
                break;
            case "CheckedTextView":
                h9Var = new y7(rsVar, attributeSet);
                break;
            case "MultiAutoCompleteTextView":
                h9Var = new e9(rsVar, attributeSet);
                break;
            case "TextView":
                h9Var = paVar.e(rsVar, attributeSet);
                break;
            case "ImageButton":
                h9Var = new AppCompatImageButton(rsVar, attributeSet);
                break;
            case "SeekBar":
                h9Var = new j9(rsVar, attributeSet);
                break;
            case "Spinner":
                h9Var = new v9(rsVar, attributeSet);
                break;
            case "RadioButton":
                h9Var = paVar.d(rsVar, attributeSet);
                break;
            case "ToggleButton":
                h9Var = new na(rsVar, attributeSet);
                break;
            case "ImageView":
                h9Var = new AppCompatImageView(rsVar, attributeSet);
                break;
            case "AutoCompleteTextView":
                h9Var = paVar.a(rsVar, attributeSet);
                break;
            case "CheckBox":
                h9Var = paVar.c(rsVar, attributeSet);
                break;
            case "EditText":
                h9Var = new AppCompatEditText(rsVar, attributeSet);
                break;
            case "Button":
                h9Var = paVar.b(rsVar, attributeSet);
                break;
            default:
                h9Var = null;
                break;
        }
        if (h9Var == null && context != rsVar) {
            Object[] objArr = paVar.a;
            if (str.equals("view")) {
                str = attributeSet.getAttributeValue(null, "class");
            }
            try {
                objArr[0] = rsVar;
                objArr[1] = attributeSet;
                if (-1 == str.indexOf(46)) {
                    int i = 0;
                    while (true) {
                        String[] strArr = pa.g;
                        if (i < 3) {
                            View viewF = paVar.f(rsVar, str, strArr[i]);
                            if (viewF != null) {
                                objArr[0] = null;
                                objArr[1] = null;
                                view2 = viewF;
                            } else {
                                i++;
                            }
                        } else {
                            objArr[0] = null;
                            objArr[1] = null;
                        }
                    }
                } else {
                    View viewF2 = paVar.f(rsVar, str, null);
                    objArr[0] = null;
                    objArr[1] = null;
                    view2 = viewF2;
                }
            } catch (Exception unused) {
                objArr[0] = null;
                objArr[1] = null;
            } catch (Throwable th2) {
                objArr[0] = null;
                objArr[1] = null;
                throw th2;
            }
            h9Var = view2;
        }
        if (h9Var != null) {
            Context context3 = h9Var.getContext();
            if ((context3 instanceof ContextWrapper) && h9Var.hasOnClickListeners()) {
                TypedArray typedArrayObtainStyledAttributes3 = context3.obtainStyledAttributes(attributeSet, pa.c);
                String string2 = typedArrayObtainStyledAttributes3.getString(0);
                if (string2 != null) {
                    h9Var.setOnClickListener(new oa(h9Var, string2));
                }
                typedArrayObtainStyledAttributes3.recycle();
            }
            if (Build.VERSION.SDK_INT <= 28) {
                TypedArray typedArrayObtainStyledAttributes4 = rsVar.obtainStyledAttributes(attributeSet, pa.d);
                if (typedArrayObtainStyledAttributes4.hasValue(0)) {
                    ViewCompat.setAccessibilityHeading(h9Var, typedArrayObtainStyledAttributes4.getBoolean(0, false));
                }
                typedArrayObtainStyledAttributes4.recycle();
                TypedArray typedArrayObtainStyledAttributes5 = rsVar.obtainStyledAttributes(attributeSet, pa.e);
                if (typedArrayObtainStyledAttributes5.hasValue(0)) {
                    ViewCompat.setAccessibilityPaneTitle(h9Var, typedArrayObtainStyledAttributes5.getString(0));
                }
                typedArrayObtainStyledAttributes5.recycle();
                TypedArray typedArrayObtainStyledAttributes6 = rsVar.obtainStyledAttributes(attributeSet, pa.f);
                if (typedArrayObtainStyledAttributes6.hasValue(0)) {
                    ViewCompat.setScreenReaderFocusable(h9Var, typedArrayObtainStyledAttributes6.getBoolean(0, false));
                }
                typedArrayObtainStyledAttributes6.recycle();
            }
        }
        return h9Var;
    }

    /* JADX WARN: Code duplicated, block: B:69:0x00ed  */
    /* JADX WARN: Multi-variable type inference failed */
    public final boolean f(boolean z, boolean z2) throws IllegalAccessException {
        int i;
        boolean z3;
        boolean z4;
        Object obj;
        Object obj2;
        Object obj3;
        int i2;
        if (this.R) {
            return false;
        }
        int defaultNightMode = this.T;
        if (defaultNightMode == -100) {
            defaultNightMode = AppCompatDelegate.getDefaultNightMode();
        }
        int i3 = defaultNightMode;
        Context context = this.k;
        int iV = v(context, i3);
        int i4 = Build.VERSION.SDK_INT;
        LocaleListCompat localeListCompatH = i4 < 33 ? h(context) : null;
        if (!z2 && localeListCompatH != null) {
            localeListCompatH = s(context.getResources().getConfiguration());
        }
        Configuration configurationL = l(context, iV, localeListCompatH, null, false);
        boolean z5 = this.W;
        Object obj4 = this.j;
        if (z5 || !(obj4 instanceof Activity)) {
            this.W = true;
            i = this.V;
        } else {
            PackageManager packageManager = context.getPackageManager();
            if (packageManager == null) {
                i = 0;
            } else {
                if (i4 >= 29) {
                    i2 = 269221888;
                } else {
                    i2 = i4 >= 24 ? 786432 : 0;
                }
                try {
                    ActivityInfo activityInfo = packageManager.getActivityInfo(new ComponentName(context, obj4.getClass()), i2);
                    if (activityInfo != null) {
                        this.V = activityInfo.configChanges;
                    }
                } catch (PackageManager.NameNotFoundException e) {
                    Log.d("AppCompatDelegate", "Exception while getting ActivityInfo", e);
                    this.V = 0;
                }
                this.W = true;
                i = this.V;
            }
        }
        Configuration configuration = this.S;
        if (configuration == null) {
            configuration = context.getResources().getConfiguration();
        }
        int i5 = configuration.uiMode & 48;
        int i6 = configurationL.uiMode & 48;
        LocaleListCompat localeListCompatS = s(configuration);
        LocaleListCompat localeListCompatS2 = localeListCompatH == null ? null : s(configurationL);
        int i7 = i5 != i6 ? 512 : 0;
        if (localeListCompatS2 != null && !localeListCompatS.equals(localeListCompatS2)) {
            i7 |= 8196;
        }
        if (((~i) & i7) != 0 && z && this.P && ((k0 || this.Q) && (obj4 instanceof Activity))) {
            Activity activity = (Activity) obj4;
            if (activity.isChild()) {
                z3 = false;
            } else {
                if (Build.VERSION.SDK_INT >= 31 && (i7 & 8192) != 0) {
                    activity.getWindow().getDecorView().setLayoutDirection(configurationL.getLayoutDirection());
                }
                ActivityCompat.recreate(activity);
                z3 = true;
            }
        } else {
            z3 = false;
        }
        if (z3 || i7 == 0) {
            z4 = z3;
        } else {
            boolean z6 = (i & i7) == i7;
            Resources resources = context.getResources();
            Configuration configuration2 = new Configuration(resources.getConfiguration());
            configuration2.uiMode = (resources.getConfiguration().uiMode & (-49)) | i6;
            if (localeListCompatS2 != null) {
                if (Build.VERSION.SDK_INT >= 24) {
                    o8.d(configuration2, localeListCompatS2);
                } else {
                    configuration2.setLocale(localeListCompatS2.get(0));
                    configuration2.setLayoutDirection(localeListCompatS2.get(0));
                }
            }
            resources.updateConfiguration(configuration2, null);
            int i8 = Build.VERSION.SDK_INT;
            if (i8 < 26 && i8 < 28) {
                if (i8 >= 24) {
                    if (!im0.j) {
                        try {
                            Field declaredField = Resources.class.getDeclaredField("mResourcesImpl");
                            im0.i = declaredField;
                            declaredField.setAccessible(true);
                        } catch (NoSuchFieldException e2) {
                            Log.e("ResourcesFlusher", "Could not retrieve Resources#mResourcesImpl field", e2);
                        }
                        im0.j = true;
                    }
                    Field field = im0.i;
                    if (field != null) {
                        try {
                            obj2 = field.get(resources);
                        } catch (IllegalAccessException e3) {
                            Log.e("ResourcesFlusher", "Could not retrieve value from Resources#mResourcesImpl", e3);
                            obj2 = null;
                        }
                        if (obj2 != null) {
                            if (!im0.d) {
                                try {
                                    Field declaredField2 = obj2.getClass().getDeclaredField("mDrawableCache");
                                    im0.c = declaredField2;
                                    declaredField2.setAccessible(true);
                                } catch (NoSuchFieldException e4) {
                                    Log.e("ResourcesFlusher", "Could not retrieve ResourcesImpl#mDrawableCache field", e4);
                                }
                                im0.d = true;
                            }
                            Field field2 = im0.c;
                            if (field2 != null) {
                                try {
                                    obj3 = field2.get(obj2);
                                } catch (IllegalAccessException e5) {
                                    Log.e("ResourcesFlusher", "Could not retrieve value from ResourcesImpl#mDrawableCache", e5);
                                    obj3 = null;
                                }
                            } else {
                                obj3 = null;
                            }
                            if (obj3 != null) {
                                im0.k(obj3);
                            }
                        }
                    }
                } else {
                    if (!im0.d) {
                        try {
                            Field declaredField3 = Resources.class.getDeclaredField("mDrawableCache");
                            im0.c = declaredField3;
                            declaredField3.setAccessible(true);
                        } catch (NoSuchFieldException e6) {
                            Log.e("ResourcesFlusher", "Could not retrieve Resources#mDrawableCache field", e6);
                        }
                        im0.d = true;
                    }
                    Field field3 = im0.c;
                    if (field3 != null) {
                        try {
                            obj = field3.get(resources);
                        } catch (IllegalAccessException e7) {
                            Log.e("ResourcesFlusher", "Could not retrieve value from Resources#mDrawableCache", e7);
                            obj = null;
                        }
                    } else {
                        obj = null;
                    }
                    if (obj != null) {
                        im0.k(obj);
                    }
                }
            }
            int i9 = this.U;
            if (i9 != 0) {
                context.setTheme(i9);
                z4 = true;
                context.getTheme().applyStyle(this.U, true);
            } else {
                z4 = true;
            }
            if (z6 && (obj4 instanceof Activity)) {
                Activity activity2 = (Activity) obj4;
                if (activity2 instanceof LifecycleOwner) {
                    if (((LifecycleOwner) activity2).getLifecycle().getCurrentState().isAtLeast(Lifecycle.State.CREATED)) {
                        activity2.onConfigurationChanged(configuration2);
                    }
                } else if (this.Q && !this.R) {
                    activity2.onConfigurationChanged(configuration2);
                }
            }
        }
        if (z4 && (obj4 instanceof AppCompatActivity)) {
            if ((i7 & 512) != 0) {
                ((AppCompatActivity) obj4).onNightModeChanged(iV);
            }
            if ((i7 & 4) != 0) {
                ((AppCompatActivity) obj4).onLocalesChanged(localeListCompatH);
            }
        }
        if (localeListCompatS2 != null) {
            LocaleListCompat localeListCompatS3 = s(context.getResources().getConfiguration());
            if (Build.VERSION.SDK_INT >= 24) {
                o8.c(localeListCompatS3);
            } else {
                Locale.setDefault(localeListCompatS3.get(0));
            }
        }
        if (i3 == 0) {
            r(context).e();
        } else {
            s8 s8Var = this.X;
            if (s8Var != null) {
                s8Var.a();
            }
        }
        s8 s8Var2 = this.Y;
        if (i3 == 3) {
            if (s8Var2 == null) {
                s8Var2 = new s8(this, context);
                this.Y = s8Var2;
            }
            s8Var2.e();
        } else if (s8Var2 != null) {
            s8Var2.a();
        }
        return z4;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final View findViewById(int i) {
        o();
        return this.l.findViewById(i);
    }

    public final void g(Window window) {
        if (this.l != null) {
            my1.k("AppCompat has already installed itself into the Window");
            return;
        }
        Window.Callback callback = window.getCallback();
        if (callback instanceof r8) {
            my1.k("AppCompat has already installed itself into the Window");
            return;
        }
        r8 r8Var = new r8(this, callback);
        this.m = r8Var;
        window.setCallback(r8Var);
        a32 a32VarE = a32.e(this.k, null, j0);
        Drawable drawableC = a32VarE.c(0);
        if (drawableC != null) {
            window.setBackgroundDrawable(drawableC);
        }
        a32VarE.g();
        this.l = window;
        if (Build.VERSION.SDK_INT < 33 || this.g0 != null) {
            return;
        }
        setOnBackInvokedDispatcher(null);
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final Context getContextForDelegate() {
        return this.k;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final ActionBarDrawerToggle.Delegate getDrawerToggleDelegate() {
        return new d(this);
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final int getLocalNightMode() {
        return this.T;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final MenuInflater getMenuInflater() {
        rz1 rz1Var = this.p;
        if (rz1Var == null) {
            u();
            ActionBar actionBar = this.o;
            rz1Var = new rz1(actionBar != null ? actionBar.getThemedContext() : this.k);
            this.p = rz1Var;
        }
        return rz1Var;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final ActionBar getSupportActionBar() {
        u();
        return this.o;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final boolean hasWindowFeature(int i) {
        int i2;
        boolean z;
        if (i == 8) {
            Log.i("AppCompatDelegate", "You should now use the AppCompatDelegate.FEATURE_SUPPORT_ACTION_BAR id when requesting this feature.");
            i2 = 108;
        } else if (i == 9) {
            Log.i("AppCompatDelegate", "You should now use the AppCompatDelegate.FEATURE_SUPPORT_ACTION_BAR_OVERLAY id when requesting this feature.");
            i2 = 109;
        } else {
            i2 = i;
        }
        if (i2 == 1) {
            z = this.K;
        } else if (i2 == 2) {
            z = this.E;
        } else if (i2 == 5) {
            z = this.F;
        } else if (i2 == 10) {
            z = this.I;
        } else if (i2 != 108) {
            z = i2 != 109 ? false : this.H;
        } else {
            z = this.G;
        }
        return z || this.l.hasFeature(i);
    }

    public final void i(int i, w8 w8Var, MenuBuilder menuBuilder) {
        if (menuBuilder == null) {
            if (w8Var == null && i >= 0) {
                w8[] w8VarArr = this.M;
                if (i < w8VarArr.length) {
                    w8Var = w8VarArr[i];
                }
            }
            if (w8Var != null) {
                menuBuilder = w8Var.h;
            }
        }
        if ((w8Var == null || w8Var.m) && !this.R) {
            r8 r8Var = this.m;
            Window.Callback callback = this.l.getCallback();
            r8Var.getClass();
            try {
                r8Var.e = true;
                callback.onPanelClosed(i, menuBuilder);
            } finally {
                r8Var.e = false;
            }
        }
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void installViewFactory() {
        LayoutInflater layoutInflaterFrom = LayoutInflater.from(this.k);
        if (layoutInflaterFrom.getFactory() == null) {
            layoutInflaterFrom.setFactory2(this);
        } else {
            if (layoutInflaterFrom.getFactory2() instanceof e) {
                return;
            }
            Log.i("AppCompatDelegate", "The Activity's LayoutInflater already has a Factory installed so we can not install AppCompat's");
        }
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void invalidateOptionsMenu() {
        if (this.o != null) {
            u();
            if (this.o.invalidateOptionsMenu()) {
                return;
            }
            this.a0 |= 1;
            if (this.Z) {
                return;
            }
            ViewCompat.postOnAnimation(this.l.getDecorView(), this.b0);
            this.Z = true;
        }
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final boolean isHandleNativeActionModesEnabled() {
        return this.z;
    }

    public final void j(MenuBuilder menuBuilder) {
        if (this.L) {
            return;
        }
        this.L = true;
        ActionBarOverlayLayout actionBarOverlayLayout = (ActionBarOverlayLayout) this.r;
        actionBarOverlayLayout.e();
        actionBarOverlayLayout.e.dismissPopupMenus();
        Window.Callback callback = this.l.getCallback();
        if (callback != null && !this.R) {
            callback.onPanelClosed(108, menuBuilder);
        }
        this.L = false;
    }

    public final void k(w8 w8Var, boolean z) {
        v8 v8Var;
        pw pwVar;
        if (z && w8Var.a == 0 && (pwVar = this.r) != null) {
            ActionBarOverlayLayout actionBarOverlayLayout = (ActionBarOverlayLayout) pwVar;
            actionBarOverlayLayout.e();
            if (actionBarOverlayLayout.e.isOverflowMenuShowing()) {
                j(w8Var.h);
                return;
            }
        }
        WindowManager windowManager = (WindowManager) this.k.getSystemService("window");
        if (windowManager != null && w8Var.m && (v8Var = w8Var.e) != null) {
            windowManager.removeView(v8Var);
            if (z) {
                i(w8Var.a, w8Var, null);
            }
        }
        w8Var.k = false;
        w8Var.l = false;
        w8Var.m = false;
        w8Var.f = null;
        w8Var.n = true;
        if (this.N == w8Var) {
            this.N = null;
        }
        if (w8Var.a == 0) {
            B();
        }
    }

    /* JADX WARN: Code duplicated, block: B:21:0x003f  */
    /* JADX WARN: Code duplicated, block: B:23:0x004a A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:24:0x004c A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:26:0x0050  */
    /* JADX WARN: Code duplicated, block: B:28:0x0056  */
    /* JADX WARN: Code duplicated, block: B:30:0x005e  */
    /* JADX WARN: Code duplicated, block: B:32:0x0062  */
    /* JADX WARN: Code duplicated, block: B:35:0x006b  */
    /* JADX WARN: Code duplicated, block: B:38:0x006f A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:39:0x0071 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:41:0x0075  */
    /* JADX WARN: Code duplicated, block: B:44:0x007b  */
    /* JADX WARN: Code duplicated, block: B:46:0x0085  */
    /* JADX WARN: Code duplicated, block: B:58:0x00d1  */
    /* JADX WARN: Code duplicated, block: B:60:0x00d5  */
    /* JADX WARN: Code duplicated, block: B:71:0x00f1  */
    /* JADX WARN: Code duplicated, block: B:72:0x00f3  */
    /* JADX WARN: Code duplicated, block: B:74:0x00f9  */
    /* JADX WARN: Code duplicated, block: B:76:0x0107  */
    /* JADX WARN: Code duplicated, block: B:78:0x010b  */
    /* JADX WARN: Code duplicated, block: B:80:0x0113  */
    /* JADX WARN: Code duplicated, block: B:83:0x011a A[RETURN] */
    public final boolean m(KeyEvent keyEvent) {
        View decorView;
        int keyCode;
        w8 w8VarT;
        pw pwVar;
        Context context;
        boolean z;
        boolean zHideOverflowMenu;
        boolean z2;
        AudioManager audioManager;
        ActionBarOverlayLayout actionBarOverlayLayout;
        w8 w8VarT2;
        Object obj = this.j;
        if ((!(obj instanceof wp0) && !(obj instanceof AppCompatDialog)) || (decorView = this.l.getDecorView()) == null || !ViewCompat.c(decorView, keyEvent)) {
            if (keyEvent.getKeyCode() == 82) {
                r8 r8Var = this.m;
                Window.Callback callback = this.l.getCallback();
                r8Var.getClass();
                try {
                    r8Var.d = true;
                    boolean zDispatchKeyEvent = callback.dispatchKeyEvent(keyEvent);
                    r8Var.d = false;
                    if (!zDispatchKeyEvent) {
                        keyCode = keyEvent.getKeyCode();
                        if (keyEvent.getAction() == 0) {
                            if (keyCode != 4) {
                                this.O = (keyEvent.getFlags() & 128) != 0;
                                return false;
                            }
                            if (keyCode == 82) {
                                if (keyEvent.getRepeatCount() == 0) {
                                    w8VarT2 = t(0);
                                    if (!w8VarT2.m) {
                                        z(w8VarT2, keyEvent);
                                        return true;
                                    }
                                }
                            }
                            return false;
                        }
                        if (keyCode != 4) {
                            if (keyCode == 82) {
                                if (this.u == null) {
                                    w8VarT = t(0);
                                    pwVar = this.r;
                                    context = this.k;
                                    if (pwVar != null) {
                                        actionBarOverlayLayout = (ActionBarOverlayLayout) pwVar;
                                        actionBarOverlayLayout.e();
                                        if (actionBarOverlayLayout.e.canShowOverflowMenu() || ViewConfiguration.get(context).hasPermanentMenuKey()) {
                                            z = w8VarT.m;
                                            if (!z || w8VarT.l) {
                                                k(w8VarT, true);
                                                zHideOverflowMenu = z;
                                            } else if (w8VarT.k) {
                                                if (w8VarT.o) {
                                                    w8VarT.k = false;
                                                    z2 = z(w8VarT, keyEvent);
                                                } else {
                                                    z2 = true;
                                                }
                                                if (z2) {
                                                    x(w8VarT, keyEvent);
                                                    zHideOverflowMenu = true;
                                                } else {
                                                    zHideOverflowMenu = false;
                                                }
                                            } else {
                                                zHideOverflowMenu = false;
                                            }
                                        } else {
                                            ActionBarOverlayLayout actionBarOverlayLayout2 = (ActionBarOverlayLayout) this.r;
                                            actionBarOverlayLayout2.e();
                                            if (actionBarOverlayLayout2.e.isOverflowMenuShowing()) {
                                                ActionBarOverlayLayout actionBarOverlayLayout3 = (ActionBarOverlayLayout) this.r;
                                                actionBarOverlayLayout3.e();
                                                zHideOverflowMenu = actionBarOverlayLayout3.e.hideOverflowMenu();
                                            } else if (this.R || !z(w8VarT, keyEvent)) {
                                                zHideOverflowMenu = false;
                                            } else {
                                                ActionBarOverlayLayout actionBarOverlayLayout4 = (ActionBarOverlayLayout) this.r;
                                                actionBarOverlayLayout4.e();
                                                zHideOverflowMenu = actionBarOverlayLayout4.e.showOverflowMenu();
                                            }
                                        }
                                    } else {
                                        z = w8VarT.m;
                                        if (z) {
                                            k(w8VarT, true);
                                            zHideOverflowMenu = z;
                                        } else {
                                            k(w8VarT, true);
                                            zHideOverflowMenu = z;
                                        }
                                    }
                                    if (zHideOverflowMenu) {
                                        audioManager = (AudioManager) context.getApplicationContext().getSystemService("audio");
                                        if (audioManager != null) {
                                            audioManager.playSoundEffect(0);
                                            return true;
                                        }
                                        Log.w("AppCompatDelegate", "Couldn't get audio manager");
                                        return true;
                                    }
                                }
                            }
                            return false;
                        }
                        if (w()) {
                            return false;
                        }
                    }
                } catch (Throwable th) {
                    r8Var.d = false;
                    throw th;
                }
            } else {
                keyCode = keyEvent.getKeyCode();
                if (keyEvent.getAction() == 0) {
                    if (keyCode != 4) {
                        this.O = (keyEvent.getFlags() & 128) != 0;
                        return false;
                    }
                    if (keyCode == 82) {
                        if (keyEvent.getRepeatCount() == 0) {
                            w8VarT2 = t(0);
                            if (!w8VarT2.m) {
                                z(w8VarT2, keyEvent);
                                return true;
                            }
                        }
                    }
                    return false;
                }
                if (keyCode != 4) {
                    if (keyCode == 82) {
                        if (this.u == null) {
                            w8VarT = t(0);
                            pwVar = this.r;
                            context = this.k;
                            if (pwVar != null) {
                                actionBarOverlayLayout = (ActionBarOverlayLayout) pwVar;
                                actionBarOverlayLayout.e();
                                if (actionBarOverlayLayout.e.canShowOverflowMenu()) {
                                    z = w8VarT.m;
                                    if (z) {
                                        k(w8VarT, true);
                                        zHideOverflowMenu = z;
                                    } else {
                                        k(w8VarT, true);
                                        zHideOverflowMenu = z;
                                    }
                                } else {
                                    z = w8VarT.m;
                                    if (z) {
                                        k(w8VarT, true);
                                        zHideOverflowMenu = z;
                                    } else {
                                        k(w8VarT, true);
                                        zHideOverflowMenu = z;
                                    }
                                }
                            } else {
                                z = w8VarT.m;
                                if (z) {
                                    k(w8VarT, true);
                                    zHideOverflowMenu = z;
                                } else {
                                    k(w8VarT, true);
                                    zHideOverflowMenu = z;
                                }
                            }
                            if (zHideOverflowMenu) {
                                audioManager = (AudioManager) context.getApplicationContext().getSystemService("audio");
                                if (audioManager != null) {
                                    audioManager.playSoundEffect(0);
                                    return true;
                                }
                                Log.w("AppCompatDelegate", "Couldn't get audio manager");
                                return true;
                            }
                        }
                    }
                    return false;
                }
                if (w()) {
                    return false;
                }
            }
        }
        return true;
    }

    public final void n(int i) {
        w8 w8VarT = t(i);
        if (w8VarT.h != null) {
            Bundle bundle = new Bundle();
            w8VarT.h.saveActionViewStates(bundle);
            if (bundle.size() > 0) {
                w8VarT.p = bundle;
            }
            w8VarT.h.stopDispatchingItemsChanged();
            w8VarT.h.clear();
        }
        w8VarT.o = true;
        w8VarT.n = true;
        if ((i == 108 || i == 0) && this.r != null) {
            w8 w8VarT2 = t(0);
            w8VarT2.k = false;
            z(w8VarT2, null);
        }
    }

    public final void o() {
        ViewGroup viewGroup;
        if (this.A) {
            return;
        }
        int[] iArr = ni1.AppCompatTheme;
        Context context = this.k;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(iArr);
        int i = ni1.AppCompatTheme_windowActionBar;
        if (!typedArrayObtainStyledAttributes.hasValue(i)) {
            typedArrayObtainStyledAttributes.recycle();
            my1.k("You need to use a Theme.AppCompat theme (or descendant) with this activity.");
            return;
        }
        if (typedArrayObtainStyledAttributes.getBoolean(ni1.AppCompatTheme_windowNoTitle, false)) {
            requestWindowFeature(1);
        } else if (typedArrayObtainStyledAttributes.getBoolean(i, false)) {
            requestWindowFeature(108);
        }
        if (typedArrayObtainStyledAttributes.getBoolean(ni1.AppCompatTheme_windowActionBarOverlay, false)) {
            requestWindowFeature(109);
        }
        if (typedArrayObtainStyledAttributes.getBoolean(ni1.AppCompatTheme_windowActionModeOverlay, false)) {
            requestWindowFeature(10);
        }
        this.J = typedArrayObtainStyledAttributes.getBoolean(ni1.AppCompatTheme_android_windowIsFloating, false);
        typedArrayObtainStyledAttributes.recycle();
        p();
        this.l.getDecorView();
        LayoutInflater layoutInflaterFrom = LayoutInflater.from(context);
        if (this.K) {
            viewGroup = this.I ? (ViewGroup) layoutInflaterFrom.inflate(ih1.abc_screen_simple_overlay_action_mode, (ViewGroup) null) : (ViewGroup) layoutInflaterFrom.inflate(ih1.abc_screen_simple, (ViewGroup) null);
        } else if (this.J) {
            viewGroup = (ViewGroup) layoutInflaterFrom.inflate(ih1.abc_dialog_title_material, (ViewGroup) null);
            this.H = false;
            this.G = false;
        } else if (this.G) {
            TypedValue typedValue = new TypedValue();
            context.getTheme().resolveAttribute(of1.actionBarTheme, typedValue, true);
            viewGroup = (ViewGroup) LayoutInflater.from(typedValue.resourceId != 0 ? new rs(context, typedValue.resourceId) : context).inflate(ih1.abc_screen_toolbar, (ViewGroup) null);
            pw pwVar = (pw) viewGroup.findViewById(rg1.decor_content_parent);
            this.r = pwVar;
            pwVar.setWindowCallback(this.l.getCallback());
            if (this.H) {
                ((ActionBarOverlayLayout) this.r).d(109);
            }
            if (this.E) {
                ((ActionBarOverlayLayout) this.r).d(2);
            }
            if (this.F) {
                ((ActionBarOverlayLayout) this.r).d(5);
            }
        } else {
            viewGroup = null;
        }
        if (viewGroup == null) {
            throw new IllegalArgumentException("AppCompat does not support the current theme features: { windowActionBar: " + this.G + ", windowActionBarOverlay: " + this.H + ", android:windowIsFloating: " + this.J + ", windowActionModeOverlay: " + this.I + ", windowNoTitle: " + this.K + " }");
        }
        ViewCompat.setOnApplyWindowInsetsListener(viewGroup, new gv0((Object) this, (byte) 6));
        if (this.r == null) {
            this.C = (TextView) viewGroup.findViewById(rg1.title);
        }
        boolean z = wd2.a;
        try {
            Method method = viewGroup.getClass().getMethod("makeOptionalFitsSystemWindows", null);
            if (!method.isAccessible()) {
                method.setAccessible(true);
            }
            method.invoke(viewGroup, null);
        } catch (IllegalAccessException e) {
            Log.d("ViewUtils", "Could not invoke makeOptionalFitsSystemWindows", e);
        } catch (NoSuchMethodException unused) {
            Log.d("ViewUtils", "Could not find method makeOptionalFitsSystemWindows. Oh well...");
        } catch (InvocationTargetException e2) {
            Log.d("ViewUtils", "Could not invoke makeOptionalFitsSystemWindows", e2);
        }
        ContentFrameLayout contentFrameLayout = (ContentFrameLayout) viewGroup.findViewById(rg1.action_bar_activity_content);
        ViewGroup viewGroup2 = (ViewGroup) this.l.findViewById(R.id.content);
        if (viewGroup2 != null) {
            while (viewGroup2.getChildCount() > 0) {
                View childAt = viewGroup2.getChildAt(0);
                viewGroup2.removeViewAt(0);
                contentFrameLayout.addView(childAt);
            }
            viewGroup2.setId(-1);
            contentFrameLayout.setId(R.id.content);
            if (viewGroup2 instanceof FrameLayout) {
                ((FrameLayout) viewGroup2).setForeground(null);
            }
        }
        this.l.setContentView(viewGroup);
        contentFrameLayout.setAttachListener(new h8(this));
        this.B = viewGroup;
        Object obj = this.j;
        CharSequence title = obj instanceof Activity ? ((Activity) obj).getTitle() : this.q;
        if (!TextUtils.isEmpty(title)) {
            pw pwVar2 = this.r;
            if (pwVar2 != null) {
                pwVar2.setWindowTitle(title);
            } else {
                ActionBar actionBar = this.o;
                if (actionBar != null) {
                    actionBar.setWindowTitle(title);
                } else {
                    TextView textView = this.C;
                    if (textView != null) {
                        textView.setText(title);
                    }
                }
            }
        }
        ContentFrameLayout contentFrameLayout2 = (ContentFrameLayout) this.B.findViewById(R.id.content);
        View decorView = this.l.getDecorView();
        contentFrameLayout2.setDecorPadding(decorView.getPaddingLeft(), decorView.getPaddingTop(), decorView.getPaddingRight(), decorView.getPaddingBottom());
        TypedArray typedArrayObtainStyledAttributes2 = context.obtainStyledAttributes(ni1.AppCompatTheme);
        typedArrayObtainStyledAttributes2.getValue(ni1.AppCompatTheme_windowMinWidthMajor, contentFrameLayout2.getMinWidthMajor());
        typedArrayObtainStyledAttributes2.getValue(ni1.AppCompatTheme_windowMinWidthMinor, contentFrameLayout2.getMinWidthMinor());
        int i2 = ni1.AppCompatTheme_windowFixedWidthMajor;
        if (typedArrayObtainStyledAttributes2.hasValue(i2)) {
            typedArrayObtainStyledAttributes2.getValue(i2, contentFrameLayout2.getFixedWidthMajor());
        }
        int i3 = ni1.AppCompatTheme_windowFixedWidthMinor;
        if (typedArrayObtainStyledAttributes2.hasValue(i3)) {
            typedArrayObtainStyledAttributes2.getValue(i3, contentFrameLayout2.getFixedWidthMinor());
        }
        int i4 = ni1.AppCompatTheme_windowFixedHeightMajor;
        if (typedArrayObtainStyledAttributes2.hasValue(i4)) {
            typedArrayObtainStyledAttributes2.getValue(i4, contentFrameLayout2.getFixedHeightMajor());
        }
        int i5 = ni1.AppCompatTheme_windowFixedHeightMinor;
        if (typedArrayObtainStyledAttributes2.hasValue(i5)) {
            typedArrayObtainStyledAttributes2.getValue(i5, contentFrameLayout2.getFixedHeightMinor());
        }
        typedArrayObtainStyledAttributes2.recycle();
        contentFrameLayout2.requestLayout();
        this.A = true;
        w8 w8VarT = t(0);
        if (this.R || w8VarT.h != null) {
            return;
        }
        this.a0 |= 4096;
        if (this.Z) {
            return;
        }
        ViewCompat.postOnAnimation(this.l.getDecorView(), this.b0);
        this.Z = true;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void onConfigurationChanged(Configuration configuration) throws IllegalAccessException {
        if (this.G && this.A) {
            u();
            ActionBar actionBar = this.o;
            if (actionBar != null) {
                actionBar.onConfigurationChanged(configuration);
            }
        }
        z8 z8VarA = z8.a();
        Context context = this.k;
        synchronized (z8VarA) {
            z8VarA.a.l(context);
        }
        this.S = new Configuration(this.k.getResources().getConfiguration());
        f(false, false);
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void onCreate(Bundle bundle) throws IllegalAccessException {
        String strC;
        this.P = true;
        f(false, true);
        p();
        Object obj = this.j;
        if (obj instanceof Activity) {
            try {
                Activity activity = (Activity) obj;
                try {
                    strC = m41.c(activity, activity.getComponentName());
                } catch (PackageManager.NameNotFoundException e) {
                    throw new IllegalArgumentException(e);
                }
            } catch (IllegalArgumentException unused) {
                strC = null;
            }
            if (strC != null) {
                ActionBar actionBar = this.o;
                if (actionBar == null) {
                    this.c0 = true;
                } else {
                    actionBar.setDefaultDisplayHomeAsUpEnabled(true);
                }
            }
            synchronized (AppCompatDelegate.h) {
                AppCompatDelegate.d(this);
                AppCompatDelegate.g.add(new WeakReference(this));
            }
        }
        this.S = new Configuration(this.k.getResources().getConfiguration());
        this.Q = true;
    }

    @Override // android.view.LayoutInflater.Factory
    public final View onCreateView(String str, Context context, AttributeSet attributeSet) {
        return createView(null, str, context, attributeSet);
    }

    /* JADX WARN: Code duplicated, block: B:22:0x004d  */
    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void onDestroy() {
        if (this.j instanceof Activity) {
            synchronized (AppCompatDelegate.h) {
                AppCompatDelegate.d(this);
            }
        }
        if (this.Z) {
            this.l.getDecorView().removeCallbacks(this.b0);
        }
        this.R = true;
        if (this.T != -100) {
            Object obj = this.j;
            if ((obj instanceof Activity) && ((Activity) obj).isChangingConfigurations()) {
                i0.put(this.j.getClass().getName(), Integer.valueOf(this.T));
            } else {
                i0.remove(this.j.getClass().getName());
            }
        } else {
            i0.remove(this.j.getClass().getName());
        }
        ActionBar actionBar = this.o;
        if (actionBar != null) {
            actionBar.a();
        }
        s8 s8Var = this.X;
        if (s8Var != null) {
            s8Var.a();
        }
        s8 s8Var2 = this.Y;
        if (s8Var2 != null) {
            s8Var2.a();
        }
    }

    /* JADX WARN: Code duplicated, block: B:20:0x002a  */
    @Override // androidx.appcompat.view.menu.MenuBuilder.Callback
    public final boolean onMenuItemSelected(MenuBuilder menuBuilder, MenuItem menuItem) {
        w8 w8Var;
        Window.Callback callback = this.l.getCallback();
        if (callback != null && !this.R) {
            MenuBuilder rootMenu = menuBuilder.getRootMenu();
            w8[] w8VarArr = this.M;
            int length = w8VarArr != null ? w8VarArr.length : 0;
            for (int i = 0; i < length; i++) {
                w8Var = w8VarArr[i];
                if (w8Var != null && w8Var.h == rootMenu) {
                    if (w8Var != null) {
                        return callback.onMenuItemSelected(w8Var.a, menuItem);
                    }
                }
            }
            w8Var = null;
            if (w8Var != null) {
                return callback.onMenuItemSelected(w8Var.a, menuItem);
            }
        }
        return false;
    }

    /* JADX WARN: Code restructure failed: missing block: B:9:0x002c, code lost:
    
        if (r6.e.isOverflowMenuShowPending() != false) goto L10;
     */
    @Override // androidx.appcompat.view.menu.MenuBuilder.Callback
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final void onMenuModeChange(androidx.appcompat.view.menu.MenuBuilder r6) {
        /*
            r5 = this;
            pw r6 = r5.r
            r0 = 1
            r1 = 0
            if (r6 == 0) goto La2
            androidx.appcompat.widget.ActionBarOverlayLayout r6 = (androidx.appcompat.widget.ActionBarOverlayLayout) r6
            r6.e()
            androidx.appcompat.widget.DecorToolbar r6 = r6.e
            boolean r6 = r6.canShowOverflowMenu()
            if (r6 == 0) goto La2
            android.content.Context r6 = r5.k
            android.view.ViewConfiguration r6 = android.view.ViewConfiguration.get(r6)
            boolean r6 = r6.hasPermanentMenuKey()
            if (r6 == 0) goto L2e
            pw r6 = r5.r
            androidx.appcompat.widget.ActionBarOverlayLayout r6 = (androidx.appcompat.widget.ActionBarOverlayLayout) r6
            r6.e()
            androidx.appcompat.widget.DecorToolbar r6 = r6.e
            boolean r6 = r6.isOverflowMenuShowPending()
            if (r6 == 0) goto La2
        L2e:
            android.view.Window r6 = r5.l
            android.view.Window$Callback r6 = r6.getCallback()
            pw r2 = r5.r
            androidx.appcompat.widget.ActionBarOverlayLayout r2 = (androidx.appcompat.widget.ActionBarOverlayLayout) r2
            r2.e()
            androidx.appcompat.widget.DecorToolbar r2 = r2.e
            boolean r2 = r2.isOverflowMenuShowing()
            r3 = 108(0x6c, float:1.51E-43)
            if (r2 == 0) goto L5f
            pw r0 = r5.r
            androidx.appcompat.widget.ActionBarOverlayLayout r0 = (androidx.appcompat.widget.ActionBarOverlayLayout) r0
            r0.e()
            androidx.appcompat.widget.DecorToolbar r0 = r0.e
            r0.hideOverflowMenu()
            boolean r0 = r5.R
            if (r0 != 0) goto La1
            w8 r5 = r5.t(r1)
            androidx.appcompat.view.menu.MenuBuilder r5 = r5.h
            r6.onPanelClosed(r3, r5)
            return
        L5f:
            if (r6 == 0) goto La1
            boolean r2 = r5.R
            if (r2 != 0) goto La1
            boolean r2 = r5.Z
            if (r2 == 0) goto L7c
            int r2 = r5.a0
            r0 = r0 & r2
            if (r0 == 0) goto L7c
            android.view.Window r0 = r5.l
            android.view.View r0 = r0.getDecorView()
            h2 r2 = r5.b0
            r0.removeCallbacks(r2)
            r2.run()
        L7c:
            w8 r0 = r5.t(r1)
            androidx.appcompat.view.menu.MenuBuilder r2 = r0.h
            if (r2 == 0) goto La1
            boolean r4 = r0.o
            if (r4 != 0) goto La1
            android.view.View r4 = r0.g
            boolean r1 = r6.onPreparePanel(r1, r4, r2)
            if (r1 == 0) goto La1
            androidx.appcompat.view.menu.MenuBuilder r0 = r0.h
            r6.onMenuOpened(r3, r0)
            pw r5 = r5.r
            androidx.appcompat.widget.ActionBarOverlayLayout r5 = (androidx.appcompat.widget.ActionBarOverlayLayout) r5
            r5.e()
            androidx.appcompat.widget.DecorToolbar r5 = r5.e
            r5.showOverflowMenu()
        La1:
            return
        La2:
            w8 r6 = r5.t(r1)
            r6.n = r0
            r5.k(r6, r1)
            r0 = 0
            r5.x(r6, r0)
            return
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.appcompat.app.e.onMenuModeChange(androidx.appcompat.view.menu.MenuBuilder):void");
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void onPostCreate(Bundle bundle) {
        o();
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void onPostResume() {
        u();
        ActionBar actionBar = this.o;
        if (actionBar != null) {
            actionBar.setShowHideAnimationEnabled(true);
        }
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void onStart() throws IllegalAccessException {
        f(true, false);
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void onStop() {
        u();
        ActionBar actionBar = this.o;
        if (actionBar != null) {
            actionBar.setShowHideAnimationEnabled(false);
        }
    }

    public final void p() {
        if (this.l == null) {
            Object obj = this.j;
            if (obj instanceof Activity) {
                g(((Activity) obj).getWindow());
            }
        }
        if (this.l != null) {
            return;
        }
        my1.k("We have not been given a Window");
    }

    public final Context q() {
        u();
        ActionBar actionBar = this.o;
        Context themedContext = actionBar != null ? actionBar.getThemedContext() : null;
        return themedContext == null ? this.k : themedContext;
    }

    public final u8 r(Context context) {
        s8 s8Var = this.X;
        if (s8Var == null) {
            ao aoVar = ao.e;
            if (aoVar == null) {
                Context applicationContext = context.getApplicationContext();
                aoVar = new ao(applicationContext, (LocationManager) applicationContext.getSystemService("location"));
                ao.e = aoVar;
            }
            s8Var = new s8(this, aoVar);
            this.X = s8Var;
        }
        return s8Var;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final boolean requestWindowFeature(int i) {
        if (i == 8) {
            Log.i("AppCompatDelegate", "You should now use the AppCompatDelegate.FEATURE_SUPPORT_ACTION_BAR id when requesting this feature.");
            i = 108;
        } else if (i == 9) {
            Log.i("AppCompatDelegate", "You should now use the AppCompatDelegate.FEATURE_SUPPORT_ACTION_BAR_OVERLAY id when requesting this feature.");
            i = 109;
        }
        if (this.K && i == 108) {
            return false;
        }
        if (this.G && i == 1) {
            this.G = false;
        }
        if (i == 1) {
            A();
            this.K = true;
            return true;
        }
        if (i == 2) {
            A();
            this.E = true;
            return true;
        }
        if (i == 5) {
            A();
            this.F = true;
            return true;
        }
        if (i == 10) {
            A();
            this.I = true;
            return true;
        }
        if (i == 108) {
            A();
            this.G = true;
            return true;
        }
        if (i != 109) {
            return this.l.requestFeature(i);
        }
        A();
        this.H = true;
        return true;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void setContentView(int i) {
        o();
        ViewGroup viewGroup = (ViewGroup) this.B.findViewById(R.id.content);
        viewGroup.removeAllViews();
        LayoutInflater.from(this.k).inflate(i, viewGroup);
        this.m.a(this.l.getCallback());
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void setHandleNativeActionModesEnabled(boolean z) {
        this.z = z;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void setLocalNightMode(int i) throws IllegalAccessException {
        if (this.T != i) {
            this.T = i;
            if (this.P) {
                f(true, true);
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:13:0x002b  */
    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void setOnBackInvokedDispatcher(OnBackInvokedDispatcher onBackInvokedDispatcher) {
        OnBackInvokedCallback onBackInvokedCallback;
        super.setOnBackInvokedDispatcher(onBackInvokedDispatcher);
        OnBackInvokedDispatcher onBackInvokedDispatcher2 = this.g0;
        if (onBackInvokedDispatcher2 != null && (onBackInvokedCallback = this.h0) != null) {
            q8.c(onBackInvokedDispatcher2, onBackInvokedCallback);
            this.h0 = null;
        }
        if (onBackInvokedDispatcher == null) {
            Object obj = this.j;
            if (!(obj instanceof Activity) || ((Activity) obj).getWindow() == null) {
                this.g0 = onBackInvokedDispatcher;
            } else {
                this.g0 = q8.a((Activity) obj);
            }
        } else {
            this.g0 = onBackInvokedDispatcher;
        }
        B();
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void setSupportActionBar(Toolbar toolbar) {
        Object obj = this.j;
        if (obj instanceof Activity) {
            u();
            ActionBar actionBar = this.o;
            if (actionBar instanceof i) {
                my1.k("This Activity already has an action bar supplied by the window decor. Do not request Window.FEATURE_SUPPORT_ACTION_BAR and set windowActionBar to false in your theme to use a Toolbar instead.");
                return;
            }
            this.p = null;
            if (actionBar != null) {
                actionBar.a();
            }
            this.o = null;
            if (toolbar != null) {
                g gVar = new g(toolbar, obj instanceof Activity ? ((Activity) obj).getTitle() : this.q, this.m);
                this.o = gVar;
                this.m.b = gVar.c;
                toolbar.setBackInvokedCallbackEnabled(true);
            } else {
                this.m.b = null;
            }
            invalidateOptionsMenu();
        }
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void setTheme(int i) {
        this.U = i;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void setTitle(CharSequence charSequence) {
        this.q = charSequence;
        pw pwVar = this.r;
        if (pwVar != null) {
            pwVar.setWindowTitle(charSequence);
            return;
        }
        ActionBar actionBar = this.o;
        if (actionBar != null) {
            actionBar.setWindowTitle(charSequence);
            return;
        }
        TextView textView = this.C;
        if (textView != null) {
            textView.setText(charSequence);
        }
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final ActionMode startSupportActionMode(ActionMode.Callback callback) {
        ActionMode actionModeOnWindowStartingSupportActionMode;
        ViewGroup viewGroup;
        if (callback == null) {
            jj1.h("ActionMode callback can not be null.");
            return null;
        }
        ActionMode actionMode = this.u;
        if (actionMode != null) {
            actionMode.finish();
        }
        m8 m8Var = new m8(this, callback);
        u();
        ActionBar actionBar = this.o;
        AppCompatCallback appCompatCallback = this.n;
        if (actionBar != null) {
            ActionMode actionModeStartActionMode = actionBar.startActionMode(m8Var);
            this.u = actionModeStartActionMode;
            if (actionModeStartActionMode != null && appCompatCallback != null) {
                appCompatCallback.onSupportActionModeStarted(actionModeStartActionMode);
            }
        }
        if (this.u == null) {
            ViewPropertyAnimatorCompat viewPropertyAnimatorCompat = this.y;
            if (viewPropertyAnimatorCompat != null) {
                viewPropertyAnimatorCompat.cancel();
            }
            ActionMode actionMode2 = this.u;
            if (actionMode2 != null) {
                actionMode2.finish();
            }
            if (appCompatCallback == null || this.R) {
                actionModeOnWindowStartingSupportActionMode = null;
            } else {
                try {
                    actionModeOnWindowStartingSupportActionMode = appCompatCallback.onWindowStartingSupportActionMode(m8Var);
                } catch (AbstractMethodError unused) {
                    actionModeOnWindowStartingSupportActionMode = null;
                }
            }
            if (actionModeOnWindowStartingSupportActionMode != null) {
                this.u = actionModeOnWindowStartingSupportActionMode;
            } else {
                if (this.v == null) {
                    if (this.J) {
                        TypedValue typedValue = new TypedValue();
                        Context context = this.k;
                        Resources.Theme theme = context.getTheme();
                        theme.resolveAttribute(of1.actionBarTheme, typedValue, true);
                        if (typedValue.resourceId != 0) {
                            Resources.Theme themeNewTheme = context.getResources().newTheme();
                            themeNewTheme.setTo(theme);
                            themeNewTheme.applyStyle(typedValue.resourceId, true);
                            rs rsVar = new rs(context, 0);
                            rsVar.getTheme().setTo(themeNewTheme);
                            context = rsVar;
                        }
                        this.v = new ActionBarContextView(context);
                        PopupWindow popupWindow = new PopupWindow(context, (AttributeSet) null, of1.actionModePopupWindowStyle);
                        this.w = popupWindow;
                        popupWindow.setWindowLayoutType(2);
                        this.w.setContentView(this.v);
                        this.w.setWidth(-1);
                        context.getTheme().resolveAttribute(of1.actionBarSize, typedValue, true);
                        this.v.setContentHeight(TypedValue.complexToDimensionPixelSize(typedValue.data, context.getResources().getDisplayMetrics()));
                        this.w.setHeight(-2);
                        this.x = new j8(this);
                    } else {
                        ViewStubCompat viewStubCompat = (ViewStubCompat) this.B.findViewById(rg1.action_mode_bar_stub);
                        if (viewStubCompat != null) {
                            viewStubCompat.setLayoutInflater(LayoutInflater.from(q()));
                            this.v = (ActionBarContextView) viewStubCompat.a();
                        }
                    }
                }
                if (this.v != null) {
                    ViewPropertyAnimatorCompat viewPropertyAnimatorCompat2 = this.y;
                    if (viewPropertyAnimatorCompat2 != null) {
                        viewPropertyAnimatorCompat2.cancel();
                    }
                    this.v.g();
                    Context context2 = this.v.getContext();
                    ActionBarContextView actionBarContextView = this.v;
                    boolean z = this.w == null;
                    androidx.appcompat.view.a aVar = new androidx.appcompat.view.a();
                    aVar.c = context2;
                    aVar.d = actionBarContextView;
                    aVar.e = m8Var;
                    MenuBuilder defaultShowAsAction = new MenuBuilder(actionBarContextView.getContext()).setDefaultShowAsAction(1);
                    aVar.i = defaultShowAsAction;
                    defaultShowAsAction.setCallback(aVar);
                    aVar.h = z;
                    if (m8Var.a.onCreateActionMode(aVar, defaultShowAsAction)) {
                        aVar.invalidate();
                        this.v.e(aVar);
                        this.u = aVar;
                        boolean z2 = this.A && (viewGroup = this.B) != null && viewGroup.isLaidOut();
                        ActionBarContextView actionBarContextView2 = this.v;
                        if (z2) {
                            actionBarContextView2.setAlpha(qf.HUE_RED);
                            ViewPropertyAnimatorCompat viewPropertyAnimatorCompatAlpha = ViewCompat.animate(this.v).alpha(1.0f);
                            this.y = viewPropertyAnimatorCompatAlpha;
                            viewPropertyAnimatorCompatAlpha.setListener(new k8(this));
                        } else {
                            actionBarContextView2.setAlpha(1.0f);
                            this.v.setVisibility(0);
                            if (this.v.getParent() instanceof View) {
                                ViewCompat.requestApplyInsets((View) this.v.getParent());
                            }
                        }
                        if (this.w != null) {
                            this.l.getDecorView().post(this.x);
                        }
                    } else {
                        this.u = null;
                    }
                }
            }
            ActionMode actionMode3 = this.u;
            if (actionMode3 != null && appCompatCallback != null) {
                appCompatCallback.onSupportActionModeStarted(actionMode3);
            }
            B();
            this.u = this.u;
        }
        B();
        return this.u;
    }

    public final w8 t(int i) {
        w8[] w8VarArr = this.M;
        if (w8VarArr == null || w8VarArr.length <= i) {
            w8[] w8VarArr2 = new w8[i + 1];
            if (w8VarArr != null) {
                System.arraycopy(w8VarArr, 0, w8VarArr2, 0, w8VarArr.length);
            }
            this.M = w8VarArr2;
            w8VarArr = w8VarArr2;
        }
        w8 w8Var = w8VarArr[i];
        if (w8Var != null) {
            return w8Var;
        }
        w8 w8Var2 = new w8();
        w8Var2.a = i;
        w8Var2.n = false;
        w8VarArr[i] = w8Var2;
        return w8Var2;
    }

    public final void u() {
        ActionBar iVar;
        o();
        if (this.G && (iVar = this.o) == null) {
            Object obj = this.j;
            if (obj instanceof Activity) {
                iVar = new i((Activity) obj, this.H);
                this.o = iVar;
            } else if (obj instanceof Dialog) {
                iVar = new i((Dialog) obj);
                this.o = iVar;
            }
            if (iVar != null) {
                iVar.setDefaultDisplayHomeAsUpEnabled(this.c0);
            }
        }
    }

    public final int v(Context context, int i) {
        if (i != -100) {
            if (i != -1) {
                if (i != 0) {
                    if (i != 1 && i != 2) {
                        if (i != 3) {
                            my1.k("Unknown value set for night mode. Please use one of the MODE_NIGHT values from AppCompatDelegate.");
                            return 0;
                        }
                        s8 s8Var = this.Y;
                        if (s8Var == null) {
                            s8Var = new s8(this, context);
                            this.Y = s8Var;
                        }
                        return s8Var.c();
                    }
                } else if (((UiModeManager) context.getApplicationContext().getSystemService("uimode")).getNightMode() != 0) {
                    return r(context).c();
                }
            }
            return i;
        }
        return -1;
    }

    public final boolean w() {
        boolean z = this.O;
        this.O = false;
        w8 w8VarT = t(0);
        if (!w8VarT.m) {
            ActionMode actionMode = this.u;
            if (actionMode != null) {
                actionMode.finish();
                return true;
            }
            u();
            ActionBar actionBar = this.o;
            if (actionBar == null || !actionBar.collapseActionView()) {
                return false;
            }
        } else if (!z) {
            k(w8VarT, true);
            return true;
        }
        return true;
    }

    /* JADX WARN: Code duplicated, block: B:84:0x0191  */
    /* JADX WARN: Code duplicated, block: B:89:? A[RETURN, SYNTHETIC] */
    /* JADX WARN: Code restructure failed: missing block: B:71:0x0135, code lost:
    
        if (r5.getCount() > 0) goto L72;
     */
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final void x(defpackage.w8 r14, android.view.KeyEvent r15) {
        /*
            Method dump skipped, instruction units count: 408
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.appcompat.app.e.x(w8, android.view.KeyEvent):void");
    }

    public final boolean y(w8 w8Var, int i, KeyEvent keyEvent) {
        MenuBuilder menuBuilder;
        if (keyEvent.isSystem()) {
            return false;
        }
        if ((w8Var.k || z(w8Var, keyEvent)) && (menuBuilder = w8Var.h) != null) {
            return menuBuilder.performShortcut(i, keyEvent, 1);
        }
        return false;
    }

    /* JADX WARN: Code duplicated, block: B:62:0x00cf A[PHI: r6
  0x00cf: PHI (r6v2 androidx.appcompat.view.menu.MenuBuilder) = (r6v1 androidx.appcompat.view.menu.MenuBuilder), (r6v8 androidx.appcompat.view.menu.MenuBuilder) binds: [B:34:0x004e, B:60:0x00cc] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:67:0x00d9  */
    /* JADX WARN: Code duplicated, block: B:71:0x00f0  */
    /* JADX WARN: Code duplicated, block: B:74:0x00f5 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:75:0x00f7  */
    /* JADX WARN: Code duplicated, block: B:82:0x010a  */
    public final boolean z(w8 w8Var, KeyEvent keyEvent) {
        MenuBuilder menuBuilder;
        pw pwVar;
        pw pwVar2;
        l8 l8Var;
        Resources.Theme themeNewTheme;
        pw pwVar3;
        pw pwVar4;
        if (!this.R) {
            boolean z = w8Var.k;
            int i = w8Var.a;
            if (z) {
                return true;
            }
            w8 w8Var2 = this.N;
            if (w8Var2 != null && w8Var2 != w8Var) {
                k(w8Var2, false);
            }
            Window.Callback callback = this.l.getCallback();
            if (callback != null) {
                w8Var.g = callback.onCreatePanelView(i);
            }
            boolean z2 = i == 0 || i == 108;
            if (z2 && (pwVar4 = this.r) != null) {
                pwVar4.setMenuPrepared();
            }
            if (w8Var.g == null && (!z2 || !(this.o instanceof g))) {
                MenuBuilder menuBuilder2 = w8Var.h;
                if (menuBuilder2 == null || w8Var.o) {
                    if (menuBuilder2 == null) {
                        Context context = this.k;
                        if ((i == 0 || i == 108) && this.r != null) {
                            TypedValue typedValue = new TypedValue();
                            Resources.Theme theme = context.getTheme();
                            theme.resolveAttribute(of1.actionBarTheme, typedValue, true);
                            if (typedValue.resourceId != 0) {
                                themeNewTheme = context.getResources().newTheme();
                                themeNewTheme.setTo(theme);
                                themeNewTheme.applyStyle(typedValue.resourceId, true);
                                themeNewTheme.resolveAttribute(of1.actionBarWidgetTheme, typedValue, true);
                            } else {
                                theme.resolveAttribute(of1.actionBarWidgetTheme, typedValue, true);
                                themeNewTheme = null;
                            }
                            if (typedValue.resourceId != 0) {
                                if (themeNewTheme == null) {
                                    themeNewTheme = context.getResources().newTheme();
                                    themeNewTheme.setTo(theme);
                                }
                                themeNewTheme.applyStyle(typedValue.resourceId, true);
                            }
                            if (themeNewTheme != null) {
                                rs rsVar = new rs(context, 0);
                                rsVar.getTheme().setTo(themeNewTheme);
                                context = rsVar;
                            }
                        }
                        MenuBuilder menuBuilder3 = new MenuBuilder(context);
                        menuBuilder3.setCallback(this);
                        MenuBuilder menuBuilder4 = w8Var.h;
                        if (menuBuilder3 != menuBuilder4) {
                            if (menuBuilder4 != null) {
                                menuBuilder4.removeMenuPresenter(w8Var.i);
                            }
                            w8Var.h = menuBuilder3;
                            androidx.appcompat.view.menu.c cVar = w8Var.i;
                            if (cVar != null) {
                                menuBuilder3.addMenuPresenter(cVar);
                            }
                        }
                        menuBuilder2 = w8Var.h;
                        if (menuBuilder2 != null) {
                            if (z2 && (pwVar2 = this.r) != null) {
                                l8Var = this.s;
                                if (l8Var == null) {
                                    l8Var = new l8(this);
                                    this.s = l8Var;
                                }
                                pwVar2.setMenu(menuBuilder2, l8Var);
                            }
                            w8Var.h.stopDispatchingItemsChanged();
                            if (callback.onCreatePanelMenu(i, w8Var.h)) {
                                w8Var.o = false;
                            } else {
                                menuBuilder = w8Var.h;
                                if (menuBuilder != null) {
                                    if (menuBuilder != null) {
                                        menuBuilder.removeMenuPresenter(w8Var.i);
                                    }
                                    w8Var.h = null;
                                }
                                if (z2 && (pwVar = this.r) != null) {
                                    pwVar.setMenu(null, this.s);
                                }
                            }
                        }
                    } else {
                        if (z2) {
                            l8Var = this.s;
                            if (l8Var == null) {
                                l8Var = new l8(this);
                                this.s = l8Var;
                            }
                            pwVar2.setMenu(menuBuilder2, l8Var);
                        }
                        w8Var.h.stopDispatchingItemsChanged();
                        if (callback.onCreatePanelMenu(i, w8Var.h)) {
                            menuBuilder = w8Var.h;
                            if (menuBuilder != null) {
                                if (menuBuilder != null) {
                                    menuBuilder.removeMenuPresenter(w8Var.i);
                                }
                                w8Var.h = null;
                            }
                            if (z2) {
                                pwVar.setMenu(null, this.s);
                            }
                        } else {
                            w8Var.o = false;
                        }
                    }
                }
                w8Var.h.stopDispatchingItemsChanged();
                Bundle bundle = w8Var.p;
                if (bundle != null) {
                    w8Var.h.restoreActionViewStates(bundle);
                    w8Var.p = null;
                }
                if (!callback.onPreparePanel(0, w8Var.g, w8Var.h)) {
                    if (z2 && (pwVar3 = this.r) != null) {
                        pwVar3.setMenu(null, this.s);
                    }
                    w8Var.h.startDispatchingItemsChanged();
                    return false;
                }
                boolean z3 = KeyCharacterMap.load(keyEvent != null ? keyEvent.getDeviceId() : -1).getKeyboardType() != 1;
                w8Var.qwertyMode = z3;
                w8Var.h.setQwertyMode(z3);
                w8Var.h.startDispatchingItemsChanged();
            }
            w8Var.k = true;
            w8Var.l = false;
            this.N = w8Var;
            return true;
        }
        return false;
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void onSaveInstanceState(Bundle bundle) {
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void setContentView(View view) {
        o();
        ViewGroup viewGroup = (ViewGroup) this.B.findViewById(R.id.content);
        viewGroup.removeAllViews();
        viewGroup.addView(view);
        this.m.a(this.l.getCallback());
    }

    @Override // androidx.appcompat.app.AppCompatDelegate
    public final void setContentView(View view, ViewGroup.LayoutParams layoutParams) {
        o();
        ViewGroup viewGroup = (ViewGroup) this.B.findViewById(R.id.content);
        viewGroup.removeAllViews();
        viewGroup.addView(view, layoutParams);
        this.m.a(this.l.getCallback());
    }
}
