package defpackage;

import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.EncodeStrategy;
import com.bumptech.glide.load.engine.DiskCacheStrategy;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class iz extends DiskCacheStrategy {
    public final /* synthetic */ byte a;

    @Override // com.bumptech.glide.load.engine.DiskCacheStrategy
    public final boolean decodeCachedData() {
        switch (this.a) {
            case 0:
                return true;
            case 1:
                return false;
            case 2:
                return true;
            case 3:
                return false;
            default:
                return true;
        }
    }

    @Override // com.bumptech.glide.load.engine.DiskCacheStrategy
    public final boolean decodeCachedResource() {
        switch (this.a) {
            case 0:
                return true;
            case 1:
                return false;
            case 2:
                return false;
            case 3:
                return true;
            default:
                return true;
        }
    }

    @Override // com.bumptech.glide.load.engine.DiskCacheStrategy
    public final boolean isDataCacheable(DataSource dataSource) {
        switch (this.a) {
            case 0:
                return dataSource == DataSource.REMOTE;
            case 1:
                return false;
            case 2:
                return (dataSource == DataSource.DATA_DISK_CACHE || dataSource == DataSource.MEMORY_CACHE) ? false : true;
            case 3:
                return false;
            default:
                return dataSource == DataSource.REMOTE;
        }
    }

    @Override // com.bumptech.glide.load.engine.DiskCacheStrategy
    public final boolean isResourceCacheable(boolean z, DataSource dataSource, EncodeStrategy encodeStrategy) {
        switch (this.a) {
            case 0:
                return (dataSource == DataSource.RESOURCE_DISK_CACHE || dataSource == DataSource.MEMORY_CACHE) ? false : true;
            case 1:
                return false;
            case 2:
                return false;
            case 3:
                return (dataSource == DataSource.RESOURCE_DISK_CACHE || dataSource == DataSource.MEMORY_CACHE) ? false : true;
            default:
                return ((z && dataSource == DataSource.DATA_DISK_CACHE) || dataSource == DataSource.LOCAL) && encodeStrategy == EncodeStrategy.TRANSFORMED;
        }
    }
}
