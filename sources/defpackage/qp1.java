package defpackage;

import androidx.window.WindowSdkExtensions;
import androidx.window.extensions.WindowExtensions;
import androidx.window.extensions.embedding.ActivityEmbeddingComponent;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qp1 {
    public final ClassLoader a;
    public final hs b;
    public final WindowExtensions c;
    public final cq1 d;

    public qp1(ClassLoader classLoader, hs hsVar, WindowExtensions windowExtensions) {
        this.a = classLoader;
        this.b = hsVar;
        this.c = windowExtensions;
        this.d = new cq1(classLoader);
    }

    public final ActivityEmbeddingComponent a() {
        boolean zF = false;
        if (this.d.b() && yj1.b("WindowExtensions#getActivityEmbeddingComponent is not valid", new bo1(this, (byte) 0))) {
            int extensionVersion = WindowSdkExtensions.Companion.getInstance().getExtensionVersion();
            if (extensionVersion == 1) {
                zF = c();
            } else if (extensionVersion == 2) {
                zF = d();
            } else if (3 <= extensionVersion && extensionVersion < 5) {
                zF = e();
            } else if (extensionVersion == 5) {
                zF = f();
            } else if (6 <= extensionVersion && extensionVersion <= Integer.MAX_VALUE && f() && yj1.b("ActivityEmbeddingComponent#getEmbeddedActivityWindowInfo is not valid", new ap1(this)) && yj1.b("ActivityEmbeddingComponent#setEmbeddedActivityWindowInfoCallback is not valid", new jp1(this)) && yj1.b("ActivityEmbeddingComponent#clearEmbeddedActivityWindowInfoCallback is not valid", new bo1(this, (byte) 1)) && yj1.b("SplitAttributes#getDividerAttributes is not valid", zo1.INSTANCE) && yj1.b("SplitAttributes#setDividerAttributes is not valid", ip1.INSTANCE) && yj1.b("Class EmbeddedActivityWindowInfo is not valid", ko1.INSTANCE) && yj1.b("Class DividerAttributes is not valid", jo1.INSTANCE) && yj1.b("Class DividerAttributes.Builder is not valid", io1.INSTANCE)) {
                zF = true;
            }
        }
        if (!zF) {
            return null;
        }
        try {
            return this.c.getActivityEmbeddingComponent();
        } catch (UnsupportedOperationException unused) {
            return null;
        }
    }

    public final Class b() {
        Class<?> clsLoadClass = this.a.loadClass("androidx.window.extensions.embedding.ActivityEmbeddingComponent");
        clsLoadClass.getClass();
        return clsLoadClass;
    }

    public final boolean c() {
        return yj1.b("ActivityEmbeddingComponent#setEmbeddingRules is not valid", new bo1(this, (byte) 5)) && yj1.b("ActivityEmbeddingComponent#isActivityEmbedded is not valid", new bo1(this, (byte) 4)) && yj1.b("ActivityEmbeddingComponent#setSplitInfoCallback is not valid", new bo1(this, (byte) 6)) && yj1.b("SplitRule#getSplitRatio is not valid", fp1.INSTANCE) && yj1.b("SplitRule#getLayoutDirection is not valid", cp1.INSTANCE) && yj1.b("Class ActivityRule is not valid", fo1.INSTANCE) && yj1.b("Class ActivityRule.Builder is not valid", do1.INSTANCE) && yj1.b("Class SplitInfo is not valid", po1.INSTANCE) && yj1.b("Class SplitPairRule is not valid", so1.INSTANCE) && yj1.b("Class SplitPairRule.Builder is not valid", qo1.INSTANCE) && yj1.b("Class SplitPlaceholderRule is not valid", vo1.INSTANCE) && yj1.b("Class SplitPlaceholderRule.Builder is not valid", to1.INSTANCE);
    }

    public final boolean d() {
        return c() && yj1.b("ActivityEmbeddingComponent#setSplitInfoCallback is not valid", new kp1(this)) && yj1.b("ActivityEmbeddingComponent#clearSplitInfoCallback is not valid", new bo1(this, (byte) 2)) && yj1.b("ActivityEmbeddingComponent#setSplitAttributesCalculator is not valid", new lp1(this)) && yj1.b("SplitInfo#getSplitAttributes is not valid", dp1.INSTANCE) && yj1.b("SplitPlaceholderRule#getFinishPrimaryWithPlaceholder is not valid", bp1.INSTANCE) && yj1.b("SplitRule#getDefaultSplitAttributes is not valid", yo1.INSTANCE) && yj1.b("Class ActivityRule.Builder is not valid", eo1.INSTANCE) && yj1.b("Class EmbeddingRule is not valid", lo1.INSTANCE) && yj1.b("Class SplitAttributes is not valid", no1.INSTANCE) && yj1.b("Class SplitAttributesCalculatorParams is not valid", mo1.INSTANCE) && yj1.b("Class SplitAttributes.SplitType is not valid", wo1.INSTANCE) && yj1.b("Class SplitPairRule.Builder is not valid", ro1.INSTANCE) && yj1.b("Class SplitPlaceholderRule.Builder is not valid", uo1.INSTANCE);
    }

    public final boolean e() {
        return d() && yj1.b("#invalidateTopVisibleSplitAttributes is not valid", new bo1(this, (byte) 3)) && yj1.b("#updateSplitAttributes is not valid", new op1(this)) && yj1.b("SplitInfo#getToken is not valid", mp1.INSTANCE);
    }

    public final boolean f() {
        return e() && yj1.b("ActivityStack#getActivityToken is not valid", co1.INSTANCE) && yj1.b("registerActivityStackCallback is not valid", new hp1(this)) && yj1.b("unregisterActivityStackCallback is not valid", new np1(this)) && yj1.b("#pin(unPin)TopActivityStack is not valid", new gp1(this)) && yj1.b("updateSplitAttributes is not valid", new pp1(this)) && yj1.b("SplitInfo#getSplitInfoToken is not valid", ep1.INSTANCE) && yj1.b("Class AnimationBackground is not valid", ho1.INSTANCE) && yj1.b("Class ActivityStack.Token is not valid", go1.INSTANCE) && yj1.b("Class WindowAttributes is not valid", xo1.INSTANCE) && yj1.b("SplitInfo.Token is not valid", oo1.INSTANCE);
    }
}
