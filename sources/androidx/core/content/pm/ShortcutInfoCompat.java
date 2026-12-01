package androidx.core.content.pm;

import android.content.ComponentName;
import android.content.Intent;
import android.content.pm.ShortcutInfo;
import android.os.Build;
import android.os.Bundle;
import android.os.PersistableBundle;
import android.os.UserHandle;
import android.text.TextUtils;
import androidx.core.content.LocusIdCompat;
import androidx.core.graphics.drawable.IconCompat;
import defpackage.f1;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ShortcutInfoCompat {
    public static final int SURFACE_LAUNCHER = 1;
    public PersistableBundle a;

    public static LocusIdCompat getLocusId(ShortcutInfo shortcutInfo) {
        String string;
        if (Build.VERSION.SDK_INT >= 29) {
            if (shortcutInfo.getLocusId() == null) {
                return null;
            }
            return LocusIdCompat.toLocusIdCompat(shortcutInfo.getLocusId());
        }
        PersistableBundle extras = shortcutInfo.getExtras();
        if (extras == null || (string = extras.getString("extraLocusId")) == null) {
            return null;
        }
        return new LocusIdCompat(string);
    }

    public ComponentName getActivity() {
        return null;
    }

    public Set<String> getCategories() {
        return null;
    }

    public CharSequence getDisabledMessage() {
        return null;
    }

    public int getDisabledReason() {
        return 0;
    }

    public int getExcludedFromSurfaces() {
        return 0;
    }

    public PersistableBundle getExtras() {
        return this.a;
    }

    public IconCompat getIcon() {
        return null;
    }

    public String getId() {
        return null;
    }

    public Intent getIntent() {
        throw null;
    }

    public Intent[] getIntents() {
        throw null;
    }

    public long getLastChangedTimestamp() {
        return 0L;
    }

    public CharSequence getLongLabel() {
        return null;
    }

    public String getPackage() {
        return null;
    }

    public int getRank() {
        return 0;
    }

    public CharSequence getShortLabel() {
        return null;
    }

    public Bundle getTransientExtras() {
        return null;
    }

    public UserHandle getUserHandle() {
        return null;
    }

    public boolean hasKeyFieldsOnly() {
        return false;
    }

    public boolean isCached() {
        return false;
    }

    public boolean isDeclaredInManifest() {
        return false;
    }

    public boolean isDynamic() {
        return false;
    }

    public boolean isEnabled() {
        return true;
    }

    public boolean isExcludedFromSurfaces(int i) {
        return false;
    }

    public boolean isImmutable() {
        return false;
    }

    public boolean isPinned() {
        return false;
    }

    public ShortcutInfo toShortcutInfo() {
        ShortcutInfo.Builder intents = new ShortcutInfo.Builder(null, null).setShortLabel(null).setIntents(null);
        if (!TextUtils.isEmpty(null)) {
            intents.setLongLabel(null);
        }
        if (!TextUtils.isEmpty(null)) {
            intents.setDisabledMessage(null);
        }
        intents.setRank(0);
        PersistableBundle persistableBundle = this.a;
        if (persistableBundle != null) {
            intents.setExtras(persistableBundle);
        }
        int i = Build.VERSION.SDK_INT;
        if (i >= 29) {
            intents.setLongLived(false);
        } else {
            PersistableBundle persistableBundle2 = this.a;
            if (persistableBundle2 == null) {
                persistableBundle2 = new PersistableBundle();
                this.a = persistableBundle2;
            }
            persistableBundle2.putBoolean("extraLongLived", false);
            intents.setExtras(this.a);
        }
        if (i >= 33) {
            f1.i(intents);
        }
        return intents.build();
    }

    public LocusIdCompat getLocusId() {
        return null;
    }
}
