package defpackage;

import android.content.Context;
import android.database.Cursor;
import android.net.Uri;
import android.os.Environment;
import android.provider.MediaStore;
import android.text.TextUtils;
import com.bumptech.glide.Priority;
import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.data.DataFetcher;
import com.bumptech.glide.load.data.mediastore.MediaStoreUtil;
import com.bumptech.glide.load.model.ModelLoader;
import java.io.File;
import java.io.FileNotFoundException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class me1 implements DataFetcher {
    public static final String[] k = {"_data"};
    public final Context a;
    public final ModelLoader b;
    public final ModelLoader c;
    public final Uri d;
    public final int e;
    public final int f;
    public final Options g;
    public final Class h;
    public volatile boolean i;
    public volatile DataFetcher j;

    public me1(Context context, ModelLoader modelLoader, ModelLoader modelLoader2, Uri uri, int i, int i2, Options options, Class cls) {
        this.a = context.getApplicationContext();
        this.b = modelLoader;
        this.c = modelLoader2;
        this.d = uri;
        this.e = i;
        this.f = i2;
        this.g = options;
        this.h = cls;
    }

    public final DataFetcher a() throws Throwable {
        ModelLoader.LoadData loadDataBuildLoadData;
        Throwable th;
        boolean zIsExternalStorageLegacy = Environment.isExternalStorageLegacy();
        Cursor cursor = null;
        Context context = this.a;
        Options options = this.g;
        int i = this.f;
        int i2 = this.e;
        if (zIsExternalStorageLegacy) {
            Uri uri = this.d;
            try {
                Cursor cursorQuery = context.getContentResolver().query(uri, k, null, null, null);
                if (cursorQuery != null) {
                    try {
                        if (cursorQuery.moveToFirst()) {
                            String string = cursorQuery.getString(cursorQuery.getColumnIndexOrThrow("_data"));
                            if (TextUtils.isEmpty(string)) {
                                throw new FileNotFoundException("File path was empty in media store for: " + uri);
                            }
                            File file = new File(string);
                            cursorQuery.close();
                            loadDataBuildLoadData = this.b.buildLoadData(file, i2, i, options);
                        }
                    } catch (Throwable th2) {
                        th = th2;
                        cursor = cursorQuery;
                        if (cursor == null) {
                            throw th;
                        }
                        cursor.close();
                        throw th;
                    }
                }
                throw new FileNotFoundException("Failed to media store entry for: " + uri);
            } catch (Throwable th3) {
                th = th3;
            }
        } else {
            Uri requireOriginal = this.d;
            boolean zIsAndroidPickerUri = MediaStoreUtil.isAndroidPickerUri(requireOriginal);
            ModelLoader modelLoader = this.c;
            if (zIsAndroidPickerUri) {
                loadDataBuildLoadData = modelLoader.buildLoadData(requireOriginal, i2, i, options);
            } else {
                if (context.checkSelfPermission("android.permission.ACCESS_MEDIA_LOCATION") == 0) {
                    requireOriginal = MediaStore.setRequireOriginal(requireOriginal);
                }
                loadDataBuildLoadData = modelLoader.buildLoadData(requireOriginal, i2, i, options);
            }
        }
        if (loadDataBuildLoadData != null) {
            return loadDataBuildLoadData.fetcher;
        }
        return null;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public final void cancel() {
        this.i = true;
        DataFetcher dataFetcher = this.j;
        if (dataFetcher != null) {
            dataFetcher.cancel();
        }
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public final void cleanup() {
        DataFetcher dataFetcher = this.j;
        if (dataFetcher != null) {
            dataFetcher.cleanup();
        }
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public final Class getDataClass() {
        return this.h;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public final DataSource getDataSource() {
        return DataSource.LOCAL;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public final void loadData(Priority priority, DataFetcher.DataCallback dataCallback) throws Throwable {
        try {
            DataFetcher dataFetcherA = a();
            if (dataFetcherA == null) {
                dataCallback.a(new IllegalArgumentException("Failed to build fetcher for: " + this.d));
            } else {
                this.j = dataFetcherA;
                if (this.i) {
                    cancel();
                } else {
                    dataFetcherA.loadData(priority, dataCallback);
                }
            }
        } catch (FileNotFoundException e) {
            dataCallback.a(e);
        }
    }
}
