package androidx.activity.result;

import android.provider.MediaStore;
import androidx.activity.result.contract.ActivityResultContracts;
import androidx.activity.result.contract.c;
import androidx.activity.result.contract.d;
import androidx.activity.result.contract.e;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PickVisualMediaRequest {
    public final e a = e.INSTANCE;
    public final int b;
    public final d c;

    public PickVisualMediaRequest() {
        ActivityResultContracts.PickMultipleVisualMedia.Companion.getClass();
        ActivityResultContracts.PickVisualMedia.Companion.getClass();
        this.b = c.c() ? MediaStore.getPickImagesMaxLimit() : Integer.MAX_VALUE;
        this.c = d.INSTANCE;
    }

    public final long getAccentColor() {
        return 0L;
    }

    public final ActivityResultContracts.PickVisualMedia.DefaultTab getDefaultTab() {
        return this.c;
    }

    public final int getMaxItems() {
        return this.b;
    }

    public final ActivityResultContracts.PickVisualMedia.MediaCapabilities getMediaCapabilitiesForTranscoding() {
        return null;
    }

    public final ActivityResultContracts.PickVisualMedia.VisualMediaType getMediaType() {
        return this.a;
    }

    public final boolean isCustomAccentColorApplied() {
        return false;
    }

    public final boolean isOrderedSelection() {
        return false;
    }
}
