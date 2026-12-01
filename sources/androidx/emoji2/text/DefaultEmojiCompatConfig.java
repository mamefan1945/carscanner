package androidx.emoji2.text;

import android.content.Context;
import android.content.Intent;
import android.content.pm.ApplicationInfo;
import android.content.pm.PackageManager;
import android.content.pm.ProviderInfo;
import android.content.pm.ResolveInfo;
import android.content.pm.Signature;
import android.os.Build;
import android.util.Log;
import defpackage.nc1;
import defpackage.ob0;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class DefaultEmojiCompatConfig {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class DefaultEmojiCompatConfigFactory {
        public final DefaultEmojiCompatConfigHelper a;

        public DefaultEmojiCompatConfigFactory(DefaultEmojiCompatConfigHelper defaultEmojiCompatConfigHelper) {
            this.a = defaultEmojiCompatConfigHelper == null ? Build.VERSION.SDK_INT >= 28 ? new DefaultEmojiCompatConfigHelper_API28() : new DefaultEmojiCompatConfigHelper() : defaultEmojiCompatConfigHelper;
        }

        public EmojiCompat.Config create(Context context) {
            ProviderInfo providerInfo;
            ob0 ob0Var;
            ApplicationInfo applicationInfo;
            PackageManager packageManager = context.getPackageManager();
            nc1.f(packageManager, "Package manager required to locate emoji font provider");
            Intent intent = new Intent("androidx.content.action.LOAD_EMOJI_FONT");
            DefaultEmojiCompatConfigHelper defaultEmojiCompatConfigHelper = this.a;
            Iterator<ResolveInfo> it = defaultEmojiCompatConfigHelper.queryIntentContentProviders(packageManager, intent, 0).iterator();
            while (true) {
                if (!it.hasNext()) {
                    providerInfo = null;
                    break;
                }
                providerInfo = defaultEmojiCompatConfigHelper.getProviderInfo(it.next());
                if (providerInfo != null && (applicationInfo = providerInfo.applicationInfo) != null && (applicationInfo.flags & 1) == 1) {
                    break;
                }
            }
            if (providerInfo == null) {
                ob0Var = null;
            } else {
                try {
                    String str = providerInfo.authority;
                    String str2 = providerInfo.packageName;
                    Signature[] signingSignatures = defaultEmojiCompatConfigHelper.getSigningSignatures(packageManager, str2);
                    ArrayList arrayList = new ArrayList();
                    for (Signature signature : signingSignatures) {
                        arrayList.add(signature.toByteArray());
                    }
                    ob0Var = new ob0(str, str2, "emojicompat-emoji-font", Collections.singletonList(arrayList), null, null);
                } catch (PackageManager.NameNotFoundException e) {
                    Log.wtf("emoji2.text.DefaultEmojiConfig", e);
                    ob0Var = null;
                }
            }
            if (ob0Var == null) {
                return null;
            }
            return new FontRequestEmojiCompatConfig(context, ob0Var);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class DefaultEmojiCompatConfigHelper {
        public ProviderInfo getProviderInfo(ResolveInfo resolveInfo) {
            return resolveInfo.providerInfo;
        }

        public Signature[] getSigningSignatures(PackageManager packageManager, String str) {
            return packageManager.getPackageInfo(str, 64).signatures;
        }

        public List<ResolveInfo> queryIntentContentProviders(PackageManager packageManager, Intent intent, int i) {
            return packageManager.queryIntentContentProviders(intent, i);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class DefaultEmojiCompatConfigHelper_API28 extends DefaultEmojiCompatConfigHelper {
        @Override // androidx.emoji2.text.DefaultEmojiCompatConfig.DefaultEmojiCompatConfigHelper
        public final Signature[] getSigningSignatures(PackageManager packageManager, String str) {
            return packageManager.getPackageInfo(str, 64).signatures;
        }
    }

    private DefaultEmojiCompatConfig() {
    }

    public static FontRequestEmojiCompatConfig create(Context context) {
        return (FontRequestEmojiCompatConfig) new DefaultEmojiCompatConfigFactory(null).create(context);
    }
}
